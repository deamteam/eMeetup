using System.Globalization;
using System.Net;
using eMeetup.Common.Domain;
using eMeetup.Modules.Users.Application.Abstractions.Identity;
using eMeetup.Modules.Users.Domain.Users;
using Microsoft.Extensions.Logging;

namespace eMeetup.Modules.Users.Infrastructure.Identity;

internal sealed class IdentityProviderService(
    KeyCloakClient keyCloakClient,
    ILogger<IdentityProviderService> logger)
    : IIdentityProviderService
{
    private const string PasswordCredentialType = "Password";

    // ───────────────────────── Регистрация ─────────────────────────

    // POST /admin/realms/{realm}/users
    public async Task<Result<Guid>> RegisterUserAsync(
        UserModel user,
        CancellationToken cancellationToken = default)
    {
        var representation = new UserRepresentation(
            Username: user.Username,
            Email: user.Email,
            EmailVerified: false,
            Enabled: true,
            Credentials:
            [
                new CredentialRepresentation(PasswordCredentialType, user.Password, false)
            ]);

        try
        {
            var identityId = await keyCloakClient.RegisterUserAsync(representation, cancellationToken);

            logger.LogInformation(
                "User registered in Keycloak: {Email} -> {IdentityId}",
                user.Email, identityId);

            return identityId;
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Conflict)
        {
            logger.LogWarning(ex, "Keycloak registration conflict for {Email}", user.Email);
            return Result.Failure<Guid>(IdentityProviderErrors.EmailIsNotUnique);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Keycloak registration HTTP error for {Email}: {StatusCode}",
                user.Email, ex.StatusCode);
            return Result.Failure<Guid>(IdentityProviderErrors.RegistrationFailed);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Keycloak registration failed for {Email}", user.Email);
            return Result.Failure<Guid>(IdentityProviderErrors.RegistrationFailed);
        }
    }

    // ───────────────────────── Чтение ─────────────────────────

    // GET /admin/realms/{realm}/users/{id}
    public async Task<Result<UserIdentityModel>> GetUserAsync(
        Guid identityId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var kc = await keyCloakClient.GetUserAsync(identityId, cancellationToken);

            if (kc is null)
            {
                logger.LogWarning("Keycloak user {IdentityId} not found", identityId);
                return Result.Failure<UserIdentityModel>(IdentityProviderErrors.NotFound);
            }

            return Result.Success(new UserIdentityModel(
                IdentityId: identityId,
                Email: kc.Email ?? string.Empty,
                UserName: kc.Username ?? string.Empty,
                EmailVerified: kc.EmailVerified,
                Enabled: kc.Enabled));
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            logger.LogWarning(ex, "Keycloak user {IdentityId} not found", identityId);
            return Result.Failure<UserIdentityModel>(IdentityProviderErrors.NotFound);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Keycloak get user {IdentityId} failed", identityId);
            return Result.Failure<UserIdentityModel>(IdentityProviderErrors.Unknown);
        }
    }

    // ───────────────────────── Обновление identity-полей ─────────────────────────

    // PUT /admin/realms/{realm}/users/{id} — меняет email, сбрасывает emailVerified
    public async Task<Result> UpdateEmailAsync(
        Guid identityId,
        string newEmail,
        CancellationToken cancellationToken = default)
    {
        return await UpdateIdentityAsync(identityId, kc =>
        {
            kc.Email = newEmail;
            kc.EmailVerified = false;
        }, cancellationToken);
    }

    // PUT /admin/realms/{realm}/users/{id} — меняет username (login)
    public async Task<Result> UpdateUserNameAsync(
        Guid identityId,
        string newUserName,
        CancellationToken cancellationToken = default)
    {
        return await UpdateIdentityAsync(identityId, kc => kc.Username = newUserName, cancellationToken);
    }

    // PUT /admin/realms/{realm}/users/{id} — включить/выключить пользователя
    public async Task<Result> SetEnabledAsync(
        Guid identityId,
        bool enabled,
        CancellationToken cancellationToken = default)
    {
        return await UpdateIdentityAsync(identityId, kc => kc.Enabled = enabled, cancellationToken);
    }

    // PUT /admin/realms/{realm}/users/{id} — подтвердить email
    public async Task<Result> SetEmailVerifiedAsync(
        Guid identityId,
        bool verified,
        CancellationToken cancellationToken = default)
    {
        return await UpdateIdentityAsync(identityId, kc => kc.EmailVerified = verified, cancellationToken);
    }

    // PUT /admin/realms/{realm}/users/{id}/reset-password
    public async Task<Result> ResetPasswordAsync(
        Guid identityId,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var credential = new CredentialRepresentation(PasswordCredentialType, newPassword, false);
            await keyCloakClient.ResetPasswordAsync(identityId, credential, cancellationToken);

            logger.LogInformation("Password reset for {IdentityId}", identityId);
            return Result.Success();
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return Result.Failure(IdentityProviderErrors.NotFound);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Keycloak password reset {IdentityId} failed", identityId);
            return Result.Failure(IdentityProviderErrors.ResetPasswordFailed);
        }
    }

    // ───────────────────────── Удаление ─────────────────────────

    // DELETE /admin/realms/{realm}/users/{id}
    public async Task<Result> DeleteUserAsync(
        Guid identityId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await keyCloakClient.DeleteUserAsync(identityId, cancellationToken);
            logger.LogInformation("Keycloak user {IdentityId} deleted", identityId);
            return Result.Success();
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            // Идемпотентно: пользователя уже нет — считаем успехом
            logger.LogWarning("Keycloak user {IdentityId} already absent", identityId);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Keycloak delete user {IdentityId} failed", identityId);
            return Result.Failure(IdentityProviderErrors.DeleteFailed);
        }
    }

    // ───────────────────────── Синхронизация picture в JWT ─────────────────────────

    /// <summary>
    /// Синхронизирует picture в Keycloak, чтобы он попадал в JWT.
    /// Пишет ТОЛЬКО атрибут picture (мержит с существующими Attributes).
    /// preferred_username уже есть в токене — его трогать не нужно.
    /// Вызывать ТОЛЬКО если Events-модуль читает OrganizerAvatarUri из токена.
    /// Если snapshot в Activity обновляется через UserUpdatedIntegrationEvent — НЕ НУЖНО.
    /// </summary>
    public async Task<Result> SyncAvatarAsync(
        Guid identityId,
        string? avatarUri,
        CancellationToken cancellationToken = default)
    {
        return await UpdateIdentityAsync(identityId, kc =>
        {
            // Мержим Attributes, не перезаписываем — сохраняем чужие ключи
            kc.Attributes ??= new Dictionary<string, List<string>>();

            if (!string.IsNullOrWhiteSpace(avatarUri))
                kc.Attributes["picture"] = [avatarUri.Trim()];
            else
                kc.Attributes.Remove("picture");
        }, cancellationToken);
    }

    // ───────────────────────── Внутренний helper ─────────────────────────

    /// <summary>
    /// Читает текущего пользователя из Keycloak, применяет мутацию и сохраняет.
    /// Не перезаписывает поля, которые мутация не трогает (EmailVerified, Enabled и т.д.).
    /// </summary>
    private async Task<Result> UpdateIdentityAsync(
        Guid identityId,
        Action<UserProfileRepresentation> mutate,
        CancellationToken cancellationToken)
    {
        try
        {
            var current = await keyCloakClient.GetUserAsync(identityId, cancellationToken);
            if (current is null)
            {
                logger.LogWarning("Keycloak user {IdentityId} not found for update", identityId);
                return Result.Failure(IdentityProviderErrors.NotFound);
            }

            mutate(current);
            await keyCloakClient.UpdateUserAsync(identityId, current, cancellationToken);

            logger.LogInformation("Keycloak user {IdentityId} updated", identityId);
            return Result.Success();
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            logger.LogWarning(ex, "Keycloak user {IdentityId} not found on update", identityId);
            return Result.Failure(IdentityProviderErrors.NotFound);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Conflict)
        {
            logger.LogError(ex, "Keycloak conflict updating {IdentityId}", identityId);
            return Result.Failure(IdentityProviderErrors.Conflict);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Keycloak update {IdentityId} failed", identityId);
            return Result.Failure(IdentityProviderErrors.Unknown);
        }
    }
}
