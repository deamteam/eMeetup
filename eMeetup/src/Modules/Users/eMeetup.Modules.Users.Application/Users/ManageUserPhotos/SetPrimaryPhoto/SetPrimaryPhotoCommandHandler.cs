using System.Net;
using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Users.Application.Abstractions.Data;
using eMeetup.Modules.Users.Application.Abstractions.Identity;
using eMeetup.Modules.Users.Domain.Interfaces.Repositories;
using eMeetup.Modules.Users.Domain.Interfaces.Services;
using eMeetup.Modules.Users.Domain.Users;
using Microsoft.Extensions.Logging;

namespace eMeetup.Modules.Users.Application.Users.ManageUserPhotos.SetPrimaryPhoto;

internal sealed class SetPrimaryPhotoCommandHandler(
    IUserRepository userRepository,
    IUserPhotoUpdateService photoUpdateService,
    IUserPhotoRepository photoRepository,
    IIdentityProviderService identityProviderService,
    IUnitOfWork unitOfWork,
    ILogger<SetPrimaryPhotoCommandHandler> logger)
    : ICommandHandler<SetPrimaryPhotoCommand>
{
    private const int MaxKeycloakRetries = 3;

    public async Task<Result> Handle(SetPrimaryPhotoCommand request, CancellationToken cancellationToken)
    {
        using var loggerScope = logger.BeginScope("SetPrimaryPhoto {identityId} {photoId}",
            request.IdentityId, request.PhotoId);

        logger.LogInformation("Starting primary photo change for user {identityId}, photo {photoId}",
            request.IdentityId, request.PhotoId);

        try
        {
            // 1. Пользователь
            var user = await userRepository.GetByIdentityIdAsync(request.IdentityId, cancellationToken);
            if (user == null)
                return Result.Failure(UserErrors.NotFoundByIdentity(request.IdentityId));

            // 2. Запоминаем текущий primary URL
            var originalPrimaryPhotoUrl = await photoRepository.GetPrimaryPhotoUrlAsync(user.Id, cancellationToken);

            // 3. Подготавливаем изменения в EF-трекере (без SaveChanges)
            var setResult = await photoUpdateService.SetPrimaryPhotoAsync(
                user.Id, request.PhotoId, cancellationToken);

            if (setResult.IsFailure)
            {
                logger.LogWarning("Failed to set primary photo {photoId} for user {userId}: {error}",
                    request.PhotoId, user.Id, setResult.Error);
                return setResult;
            }

            // 4. Получаем URL нового главного фото
            var newPrimaryUrl = await photoRepository.GetPrimaryPhotoUrlAsync(user.Id, cancellationToken);

            if (string.IsNullOrEmpty(newPrimaryUrl))
            {
                logger.LogError("New primary photo URL is empty for user {userId}", user.Id);
                return Result.Failure(UserErrors.PhotoUpdateFailed("Primary photo URL is empty after update"));
            }

            // 5. Обновляем домен (поднимает UserProfileUpdatedDomainEvent)
            user.UpdateAvatarUri(newPrimaryUrl);

            // 6. Keycloak — ДО SaveChanges
            if (newPrimaryUrl != originalPrimaryPhotoUrl)
            {
                var keycloakResult = await SyncKeycloakAvatarWithRetryAsync(
                    identityId: user.IdentityId,
                    avatarUri: newPrimaryUrl,
                    cancellationToken: cancellationToken);

                if (keycloakResult.IsFailure)
                {
                    logger.LogError(
                        "Keycloak avatar sync failed for {identityId}: {error}. Aborting before SaveChanges.",
                        request.IdentityId, keycloakResult.Error);

                    // БД не тронута (SaveChanges не было), откатывать нечего
                    return Result.Failure(keycloakResult.Error);
                }

                logger.LogInformation("Keycloak avatar synced for {identityId}: {avatarUri}",
                    request.IdentityId, newPrimaryUrl);
            }
            else
            {
                logger.LogDebug("Primary photo URL unchanged, skipping Keycloak sync");
            }

            // 7. Атомарное сохранение: БД + Outbox
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Primary photo changed successfully for user {identityId}", request.IdentityId);
            return Result.Success();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Set primary photo cancelled for {identityId}", request.IdentityId);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Set primary photo failed for {identityId}", request.IdentityId);
            return Result.Failure(UserErrors.PhotoUpdateFailed(ex.Message));
        }
    }

    // ───────────────────────── Keycloak sync ─────────────────────────

    private async Task<Result> SyncKeycloakAvatarWithRetryAsync(
        Guid identityId,
        string? avatarUri,
        CancellationToken cancellationToken)
    {
        var attempt = 0;

        while (attempt < MaxKeycloakRetries)
        {
            attempt++;

            try
            {
                var result = await identityProviderService.SyncAvatarAsync(
                    identityId, avatarUri, cancellationToken);

                if (result.IsSuccess)
                {
                    logger.LogDebug("Keycloak avatar sync succeeded on attempt {attempt}", attempt);
                    return Result.Success();
                }

                switch (result.Error.Type)
                {
                    case ErrorType.Conflict:
                        if (attempt >= MaxKeycloakRetries)
                            return Result.Failure(IdentityProviderErrors.Conflict);

                        var conflictDelay = TimeSpan.FromMilliseconds(100 * Math.Pow(2, attempt));
                        logger.LogWarning(
                            "Keycloak conflict on sync (attempt {attempt}/{max}), retrying in {delay}ms",
                            attempt, MaxKeycloakRetries, conflictDelay.TotalMilliseconds);
                        await Task.Delay(conflictDelay, cancellationToken);
                        continue;

                    case ErrorType.NotFound:
                        return Result.Failure(IdentityProviderErrors.NotFound);

                    case ErrorType.Unauthorized:
                    case ErrorType.Forbidden:
                        logger.LogError("Keycloak authorization failed for {identityId}", identityId);
                        return Result.Failure(IdentityProviderErrors.Unknown);

                    default:
                        return Result.Failure(result.Error);
                }
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.RequestTimeout)
            {
                if (attempt >= MaxKeycloakRetries)
                    return Result.Failure(IdentityProviderErrors.Unknown);

                var delay = TimeSpan.FromMilliseconds(200 * Math.Pow(2, attempt));
                logger.LogWarning(ex,
                    "Keycloak timeout on sync (attempt {attempt}/{max}), retrying in {delay}ms",
                    attempt, MaxKeycloakRetries, delay.TotalMilliseconds);
                await Task.Delay(delay, cancellationToken);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.ServiceUnavailable)
            {
                if (attempt >= MaxKeycloakRetries)
                    return Result.Failure(IdentityProviderErrors.Unknown);

                var delay = TimeSpan.FromMilliseconds(300 * Math.Pow(2, attempt));
                logger.LogWarning(ex,
                    "Keycloak 503 on sync (attempt {attempt}/{max}), retrying in {delay}ms",
                    attempt, MaxKeycloakRetries, delay.TotalMilliseconds);
                await Task.Delay(delay, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected error syncing Keycloak avatar for {identityId}", identityId);
                return Result.Failure(IdentityProviderErrors.SyncClaimsFailed);
            }
        }

        return Result.Failure(IdentityProviderErrors.SyncClaimsFailed);
    }
}
