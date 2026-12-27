using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Users.Application.Abstractions.Data;
using eMeetup.Modules.Users.Application.Abstractions.Identity;
using eMeetup.Modules.Users.Domain.Interfaces.Repositories;
using eMeetup.Modules.Users.Domain.Users;
using Microsoft.Extensions.Logging;

namespace eMeetup.Modules.Users.Application.Users.RegisterUser;


//Если хотите — могу набросать outbox - вариант публикации UserRegisteredIntegrationEvent 
//и фоновую джобу для «осиротевших» пользователей Keycloak(сверка по sub раз в N минут).

internal sealed class RegisterUserCommandHandler(
    IIdentityProviderService identityProviderService,
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork,
    ILogger<RegisterUserCommandHandler> logger)
    : ICommandHandler<RegisterUserCommand, Guid>
{
    public async Task<Result<Guid>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var guestRole = await roleRepository.GetByNameAsync("Guest", cancellationToken);
        if (guestRole is null)
            return Result.Failure<Guid>(UserErrors.InvalidRole);

        var email = request.Email.Trim().ToLowerInvariant();
        var username = request.Username.Trim();

        using var loggerScope = logger.BeginScope(
            "UserRegistration {email} {username}", email, username);

        logger.LogInformation("Starting user registration for {email}", email);

        try
        {
            // 1. Локальная проверка уникальности
            var existing = await CheckExistingUserAsync(email, username, cancellationToken);
            if (existing.IsFailure)
                return Result.Failure<Guid>(existing.Error);

            // 2. Создание в Keycloak
            logger.LogInformation("Registering user in identity provider: {email}", email);
            var identityResult = await identityProviderService.RegisterUserAsync(
                new UserModel(email, request.Password, username),
                cancellationToken);

            if (identityResult.IsFailure)
            {
                logger.LogError("Identity registration failed for {email}: {Error}",
                    email, identityResult.Error);

                // Унификация ошибки: 409 от Keycloak -> та же ошибка, что и локальная проверка
                if (identityResult.Error == IdentityProviderErrors.EmailIsNotUnique)
                    return Result.Failure<Guid>(UserErrors.EmailAlreadyExists(email));

                return Result.Failure<Guid>(identityResult.Error);
            }

            var identityId = identityResult.Value;

            // 3. Доменная сущность
            var userResult = User.Create(email, username, identityId);
            if (userResult.IsFailure)
            {
                logger.LogError("User.Create failed for {email}: {Error}", email, userResult.Error);
                await TryCleanupIdentityUserAsync(identityId, email);
                return Result.Failure<Guid>(userResult.Error);
            }

            var user = userResult.Value;

            // ✅ Назначаем Guest (из БД)
            user.AssignRole(guestRole);

            // 4. Сохранение в БД с компенсацией при сбое
            try
            {
                userRepository.Insert(user);
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "DB save failed for {email}, compensating Keycloak user {IdentityId}",
                    email, identityId);
                await TryCleanupIdentityUserAsync(identityId, email);
                return Result.Failure<Guid>(UserErrors.DatabaseSaveFailed);
            }

            logger.LogInformation("User registered successfully: {email}, UserId: {UserId}", email, user.Id);

            return user.Id;
        }
        catch (OperationCanceledException)
        {
            // Keycloak-пользователь мог быть создан — компенсацию в фоне / outbox
            logger.LogWarning("Registration cancelled for {email}. Possible orphan in Keycloak.", email);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error during registration for {email}", email);
            return Result.Failure<Guid>(UserErrors.RegistrationFailed);
        }
    }

    private async Task<Result> CheckExistingUserAsync(
        string email, string username, CancellationToken cancellationToken)
    {
        var existingByEmail = await userRepository.GetByEmailAsync(email, cancellationToken);
        if (existingByEmail != null)
        {
            logger.LogWarning("Registration attempt with existing email: {email}", email);
            return Result.Failure(UserErrors.EmailAlreadyExists(email));
        }

        var existingByUsername = await userRepository.GetByUsernameAsync(username, cancellationToken);
        if (existingByUsername != null)
        {
            logger.LogWarning("Registration attempt with existing username: {username}", username);
            return Result.Failure(UserErrors.UsernameAlreadyExists(username));
        }

        return Result.Success();
    }

    private async Task TryCleanupIdentityUserAsync(Guid identityId, string email)
    {
        try
        {
            logger.LogWarning("Cleaning up orphaned identity user {IdentityId} ({email})", identityId, email);

            // CancellationToken.None: cleanup должен выполниться даже если запрос отменён
            var result = await identityProviderService.DeleteUserAsync(identityId, CancellationToken.None);

            if (result.IsFailure)
            {
                logger.LogError(
                    "Failed to cleanup identity user {IdentityId} ({email}): {Error}. MANUAL CLEANUP REQUIRED.",
                    identityId, email, result.Error);
            }
            else
            {
                logger.LogInformation("Identity user {IdentityId} cleaned up", identityId);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Exception during cleanup of identity user {IdentityId} ({email}). MANUAL CLEANUP REQUIRED.",
                identityId, email);
        }
    }
}
