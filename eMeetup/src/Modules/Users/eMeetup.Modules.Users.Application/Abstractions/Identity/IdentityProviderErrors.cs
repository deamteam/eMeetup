using eMeetup.Common.Domain;

namespace eMeetup.Modules.Users.Application.Abstractions.Identity;

public static class IdentityProviderErrors
{
    // ───────────────────────── Регистрация ─────────────────────────

    public static readonly Error EmailIsNotUnique = Error.Conflict(
        "Identity.EmailIsNotUnique",
        "The specified email is not unique.");

    public static readonly Error RegistrationFailed = Error.Failure(
        "Identity.RegistrationFailed",
        "Failed to register user in the identity provider.");

    // ───────────────────────── Общие ─────────────────────────

    public static readonly Error NotFound = Error.NotFound(
        "Identity.NotFound",
        "User was not found in the identity provider.");

    public static readonly Error Conflict = Error.Conflict(
        "Identity.Conflict",
        "Conflict while updating user in the identity provider.");

    public static readonly Error Unknown = Error.Failure(
        "Identity.Unknown",
        "Unknown identity provider error.");

    // ───────────────────────── Обновление ─────────────────────────

    public static readonly Error UpdateEmailFailed = Error.Failure(
        "Identity.UpdateEmailFailed",
        "Failed to update email in the identity provider.");

    public static readonly Error UpdateUserNameFailed = Error.Failure(
        "Identity.UpdateUserNameFailed",
        "Failed to update username in the identity provider.");

    public static readonly Error SetEnabledFailed = Error.Failure(
        "Identity.SetEnabledFailed",
        "Failed to change user status in the identity provider.");

    public static readonly Error SetEmailVerifiedFailed = Error.Failure(
        "Identity.SetEmailVerifiedFailed",
        "Failed to update email verification status in the identity provider.");

    public static readonly Error ResetPasswordFailed = Error.Failure(
        "Identity.ResetPasswordFailed",
        "Failed to reset password in the identity provider.");

    // ───────────────────────── Удаление ─────────────────────────

    public static readonly Error DeleteFailed = Error.Failure(
        "Identity.DeleteFailed",
        "Failed to delete user from the identity provider.");

    // ───────────────────────── Claims sync ─────────────────────────

    public static readonly Error SyncClaimsFailed = Error.Failure(
        "Identity.SyncClaimsFailed",
        "Failed to synchronize user claims with the identity provider.");
}
