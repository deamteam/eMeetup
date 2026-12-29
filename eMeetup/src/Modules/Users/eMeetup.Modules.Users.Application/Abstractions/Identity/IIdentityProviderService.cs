using eMeetup.Common.Domain;

namespace eMeetup.Modules.Users.Application.Abstractions.Identity;

public interface IIdentityProviderService
{
    Task<Result<Guid>> RegisterUserAsync(UserModel user, CancellationToken cancellationToken = default);

    Task<Result<UserIdentityModel>> GetUserAsync(Guid identityId, CancellationToken cancellationToken = default);

    Task<Result> UpdateEmailAsync(Guid identityId, string newEmail, CancellationToken cancellationToken = default);
    Task<Result> UpdateUserNameAsync(Guid identityId, string newUserName, CancellationToken cancellationToken = default);
    Task<Result> SetEnabledAsync(Guid identityId, bool enabled, CancellationToken cancellationToken = default);
    Task<Result> SetEmailVerifiedAsync(Guid identityId, bool verified, CancellationToken cancellationToken = default);
    Task<Result> ResetPasswordAsync(Guid identityId, string newPassword, CancellationToken cancellationToken = default);

    Task<Result> DeleteUserAsync(Guid identityId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Синхронизирует picture в Keycloak (мержит Attributes).
    /// Только если нужен picture в JWT. preferred_username уже в токене.
    /// </summary>
    Task<Result> SyncAvatarAsync(Guid identityId, string? avatarUri, CancellationToken cancellationToken = default);
}
