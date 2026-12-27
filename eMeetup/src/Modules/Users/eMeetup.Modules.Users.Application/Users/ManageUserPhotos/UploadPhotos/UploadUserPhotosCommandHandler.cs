using System.Data;
using System.Net;
using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Users.Application.Abstractions.Data;
using eMeetup.Modules.Users.Application.Abstractions.Identity;
using eMeetup.Modules.Users.Domain.Interfaces.Repositories;
using eMeetup.Modules.Users.Domain.Interfaces.Services;
using eMeetup.Modules.Users.Domain.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace eMeetup.Modules.Users.Application.Users.ManageUserPhotos.UploadPhotos;

internal sealed class UploadUserPhotosCommandHandler(
    IUserRepository userRepository,
    IUserPhotoUpdateService photoUpdateService,
    IUserPhotoRepository photoRepository,
    IFileStorageService fileStorageService,
    IIdentityProviderService identityProviderService,
    IUnitOfWork unitOfWork,
    ILogger<UploadUserPhotosCommandHandler> logger)
    : ICommandHandler<UploadUserPhotosCommand>
{
    private const int MaxKeycloakRetries = 3;

    public async Task<Result> Handle(UploadUserPhotosCommand request, CancellationToken cancellationToken)
    {
        using var loggerScope = logger.BeginScope("UserPhotosUpdate {identityId}", request.IdentityId);

        logger.LogInformation("Starting user photos update for {identityId}", request.IdentityId);

        try
        {
            // 1. Пользователь
            var user = await userRepository.GetByIdentityIdAsync(request.IdentityId, cancellationToken);
            if (user == null)
                return Result.Failure(UserErrors.NotFoundByIdentity(request.IdentityId));

            // 2. Валидация
            var validationResult = await photoUpdateService.ValidatePhotosAsync(
                request.Photos ?? new List<IFormFile>(),
                cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("Photo validation failed for user {userId}: {errors}",
                    user.Id, string.Join(", ", validationResult.Errors));
                return Result.Failure(UserErrors.InvalidPhotos(string.Join("; ", validationResult.Errors)));
            }

            // 3. Запоминаем текущий primary URL (до изменений)
            var originalPrimaryPhotoUrl = await photoRepository.GetPrimaryPhotoUrlAsync(user.Id, cancellationToken);

            // 4. Подготовка изменений. Передаем deleteAll: false, так как это эндпоинт загрузки.
            //    Если request.Photos пустой, сервис просто вернет текущее главное фото (no-op).
            var photoUpdateResult = await photoUpdateService.UpdateUserPhotosAsync(
                user.Id,
                request.Photos,
                request.IsPrimary,
                deleteAll: false,
                cancellationToken);

            if (!photoUpdateResult.Success)
            {
                logger.LogError("Failed to prepare photos for user {userId}: {errors}",
                    user.Id, string.Join("; ", photoUpdateResult.Errors));

                await CleanupUploadedFilesAsync(photoUpdateResult.UploadedFileUrls, cancellationToken);
                return Result.Failure(UserErrors.PhotoUpdateFailed(string.Join("; ", photoUpdateResult.Errors)));
            }

            // 5. Если фото не передавались — это no-op. Ничего не сохраняем и не трогаем Keycloak.
            if (request.Photos == null || request.Photos.Count == 0)
            {
                logger.LogInformation("No photos provided. No changes made for user {userId}", user.Id);
                return Result.Success();
            }

            // 6. Обновляем домен (поднимает UserProfileUpdatedDomainEvent)
            user.UpdateAvatarUri(photoUpdateResult.NewPrimaryPhotoUrl);

            // 7. Keycloak — ДО SaveChanges
            if (ShouldSyncKeycloak(photoUpdateResult, originalPrimaryPhotoUrl))
            {
                var keycloakResult = await SyncKeycloakAvatarWithRetryAsync(
                    identityId: user.IdentityId,
                    avatarUri: photoUpdateResult.NewPrimaryPhotoUrl,
                    cancellationToken: cancellationToken);

                if (keycloakResult.IsFailure)
                {
                    logger.LogError(
                        "Keycloak avatar sync failed for {identityId}: {error}. Aborting before SaveChanges.",
                        request.IdentityId, keycloakResult.Error);

                    await CleanupUploadedFilesAsync(photoUpdateResult.UploadedFileUrls, cancellationToken);
                    return Result.Failure(keycloakResult.Error);
                }

                logger.LogInformation("Keycloak avatar synced for {identityId}: {avatarUri}",
                    request.IdentityId, photoUpdateResult.NewPrimaryPhotoUrl);
            }

            // 8. Атомарное сохранение (БД + Outbox)
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation(
                "User photos update completed for {identityId}. Created={created}, Updated={updated}, Deleted={deleted}",
                request.IdentityId,
                photoUpdateResult.CreatedPhotos.Count,
                photoUpdateResult.UpdatedPhotos.Count,
                photoUpdateResult.DeletedPhotos.Count);

            // 9. Удаляем старые файлы S3 после коммита
            if (photoUpdateResult.FilesToDeleteAfterCommit.Count > 0)
            {
                await photoUpdateService.DeleteFilesAfterCommitAsync(
                    photoUpdateResult.FilesToDeleteAfterCommit,
                    cancellationToken);
            }

            return Result.Success();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Photos update cancelled for {identityId}", request.IdentityId);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "User photos update failed for {identityId}", request.IdentityId);
            return Result.Failure(UserErrors.PhotoUpdateFailed(ex.Message));
        }
    }

    // ───────────────────────── Keycloak sync ─────────────────────────

    private static bool ShouldSyncKeycloak(
        PhotoUpdateResult photoUpdateResult,
        string? originalPrimaryPhotoUrl)
    {
        return photoUpdateResult.NewPrimaryPhotoUrl != null &&
               photoUpdateResult.NewPrimaryPhotoUrl != originalPrimaryPhotoUrl;
    }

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

    // ───────────────────────── Очистка S3 (при откате до SaveChanges) ─────────────────────────

    private async Task CleanupUploadedFilesAsync(
        IReadOnlyCollection<string> uploadedUrls,
        CancellationToken cancellationToken)
    {
        if (uploadedUrls.Count == 0)
            return;

        logger.LogWarning("Cleaning up {count} uploaded files after pre-save failure", uploadedUrls.Count);

        foreach (var url in uploadedUrls)
        {
            try
            {
                await fileStorageService.DeleteFileAsync(url, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to delete file {url}", url);
            }
        }
    }
}
