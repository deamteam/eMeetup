using eMeetup.Common.Domain;

namespace eMeetup.Modules.Users.Domain.Users;

public static class UserErrors
{
    // ================================================================
    // === USER: LOOKUP ===
    // ================================================================

    public static Error NotFound(string userId) =>
        Error.NotFound("Users.NotFound", $"The user with the identifier '{userId}' was not found");

    public static Error NotFoundByIdentity(Guid identityId) =>
        Error.NotFound("Users.NotFoundByIdentity", $"The user with the IdentityId '{identityId}' was not found");

    public static Error EmailAlreadyExists(string email) =>
        Error.Conflict("Users.EmailAlreadyExists", $"The email address '{email}' is already registered");

    public static Error UsernameAlreadyExists(string username) =>
        Error.Conflict("Users.UsernameAlreadyExists", $"The username '{username}' is already taken");

    // ================================================================
    // === USER: BASIC VALIDATION ===
    // ================================================================

    public static Error InvalidEmail =>
        Error.Validation("Users.InvalidEmail", "Email address is required");

    public static Error InvalidUsername =>
        Error.Validation("Users.InvalidUsername", "Username is required");

    public static Error InvalidIdentityId =>
        Error.Validation("Users.InvalidIdentityId", "Identity ID is required");

    public static Error InvalidPassword =>
        Error.Validation("Users.InvalidPassword", "Password is required");

    public static Error PasswordTooShort =>
        Error.Validation("Users.PasswordTooShort", "Password must be at least 6 characters long");

    public static Error UsernameTooShort =>
        Error.Validation("Users.UsernameTooShort", "Username must be at least 3 characters long");

    // ================================================================
    // === USER: PROFILE ===
    // ================================================================

    public static Error InvalidDateOfBirth =>
        Error.Validation("Users.InvalidDateOfBirth", "You must be at least 18 years old to register");

    public static Error InvalidGender =>
        Error.Validation("Users.InvalidGender", "Invalid gender value");

    public static Error PersonalInfoAlreadySet =>
        Error.Conflict("Users.PersonalInfoAlreadySet", "Date of birth and gender cannot be changed after they are set");

    public static Error BioTooLong =>
        Error.Validation("Users.BioTooLong", "Bio cannot exceed 500 characters");

    public static Error LocalityTooLong =>
        Error.Validation("Users.LocalityTooLong", "Locality cannot exceed 100 characters");

    public static Error StreetTooLong =>
        Error.Validation("Users.StreetTooLong", "Street cannot exceed 200 characters");

    // ================================================================
    // === USER: ROLES ===
    // ================================================================

    public static Error InvalidRole =>
        Error.Validation("Users.InvalidRole", "Invalid role");

    public static Error InvalidStatusTransition =>
        Error.Validation("Users.InvalidStatusTransition", "Invalid user status transition");

    // ================================================================
    // === USER: PHOTO ===
    // ================================================================

    public static Error PhotoNotFound(Guid photoId) =>
        Error.NotFound("Users.PhotoNotFound", $"The photo with the identifier '{photoId}' was not found");

    public static Error PhotoNotOwnedByUser =>
        Error.Validation("Users.PhotoNotOwnedByUser", "The photo does not belong to this user");

    public static Error TooManyPhotos(int maxPhotos) =>
        Error.Validation("Users.TooManyPhotos", $"Maximum {maxPhotos} photos allowed per user");

    public static Error EmptyPhoto =>
        Error.Validation("Users.EmptyPhoto", "Photo file is empty");

    public static Error PhotoEmpty =>
        Error.Validation("Users.PhotoEmpty", "Photo file is empty");

    public static Error PhotoTooLarge(long maxSizeInMB) =>
        Error.Validation("Users.PhotoTooLarge", $"Photo size exceeds {maxSizeInMB}MB limit");

    public static Error TotalPhotoSizeExceeded =>
        Error.Validation("Users.TotalPhotoSizeExceeded", "Total size of all photos exceeds the limit of 50MB");

    public static Error InvalidPhotoFormat =>
        Error.Validation("Users.InvalidPhotoFormat", "Invalid photo format. Supported formats: JPEG, PNG, GIF, WEBP");

    public static Error InvalidPhotoMimeType =>
        Error.Validation("Users.InvalidPhotoMimeType", "Invalid photo MIME type");

    public static Error InvalidPhotos(string errors) =>
        Error.Failure("Users.InvalidPhotos", $"Invalid photos: {errors}");

    public static Error InvalidDisplayOrder =>
        Error.Validation("Users.InvalidDisplayOrder", "Display order cannot be negative");

    public static Error DuplicateDisplayOrder =>
        Error.Validation("Users.DuplicateDisplayOrder", "Duplicate display order found");

    public static Error NoPhotosProvided =>
        Error.Validation("Users.NoPhotosProvided", "No photos were provided for upload");

    public static Error DuplicateFileNames =>
        Error.Failure("Users.DuplicateFileNames", "Duplicate file names found");

    // ================================================================
    // === USER: PHOTO OPERATIONS ===
    // ================================================================

    public static Error PhotoUploadFailed =>
        Error.Failure("Users.PhotoUploadFailed", "Failed to upload one or more photos");

    public static Error PhotoUploadRetryFailed =>
        Error.Failure("Users.PhotoUploadRetryFailed", "Failed to upload photo after multiple retries");

    public static Error AllPhotosUploadFailed =>
        Error.Failure("Users.AllPhotosUploadFailed", "All photo uploads failed");

    public static Error PhotoUpdateFailed(string error = "Failed to update user photos") =>
        Error.Failure("Users.PhotoUpdateFailed", error);

    public static Error PhotoDomainValidationFailed =>
        Error.Validation("Users.PhotoDomainValidationFailed", "Failed to add photo to user domain model");

    public static Error PhotoCleanupFailed =>
        Error.Failure("Users.PhotoCleanupFailed", "Failed to cleanup uploaded photos");

    public static Error PhotoDeletionFailed =>
        Error.Failure("Users.PhotoDeletionFailed", "Failed to delete photo");

    // ================================================================
    // === USER: OPERATIONS ===
    // ================================================================

    public static Error RegistrationFailed =>
        Error.Failure("Users.RegistrationFailed", "User registration failed. Please try again.");

    public static Error UpdateFailed =>
        Error.Failure("Users.UpdateFailed", "Failed to update user. Please try again.");

    public static Error OperationFailed =>
        Error.Failure("Users.OperationFailed", "The operation failed. Please try again.");

    public static Error OperationCancelled =>
        Error.Failure("Users.OperationCancelled", "The operation was cancelled.");

    public static Error AtomicUpdateFailed =>
        Error.Failure("Users.AtomicUpdateFailed", "Atomic update operation failed");

    // ================================================================
    // === USER: DATABASE ===
    // ================================================================

    public static Error DatabaseSaveFailed =>
        Error.Failure("Users.DatabaseSaveFailed", "Failed to save user to database. Please try again.");

    public static Error DatabaseUpdateFailed =>
        Error.Failure("Users.DatabaseUpdateFailed", "Database update operation failed");

    public static Error DatabaseConcurrencyConflict =>
        Error.Conflict("Users.DatabaseConcurrencyConflict", "Database concurrency conflict occurred");

    // ================================================================
    // === USER: KEYCLOAK ===
    // ================================================================

    public static Error KeycloakSyncFailed =>
        Error.Failure("Users.KeycloakSyncFailed", "Failed to synchronize user changes with Keycloak");

    public static Error KeycloakUserNotFound =>
        Error.NotFound("Users.KeycloakUserNotFound", "User not found in Keycloak");

    public static Error KeycloakUpdateFailed =>
        Error.Failure("Users.KeycloakUpdateFailed", "Failed to update user in Keycloak");

    public static Error KeycloakConflict =>
        Error.Conflict("Users.KeycloakConflict", "Keycloak update conflict occurred");

    public static Error KeycloakTimeout =>
        Error.Failure("Users.KeycloakTimeout", "Keycloak request timed out");

    public static Error KeycloakAuthorizationFailed =>
        Error.Failure("Users.KeycloakAuthorizationFailed", "Authorization failed for Keycloak update");

    public static Error KeycloakServiceUnavailable =>
        Error.Failure("Users.KeycloakServiceUnavailable", "Keycloak service unavailable");
}
