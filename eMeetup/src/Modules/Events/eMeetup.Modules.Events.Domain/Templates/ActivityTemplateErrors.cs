using eMeetup.Common.Domain;

namespace eMeetup.Modules.Events.Domain.Templates;

public static class ActivityTemplateErrors
{
    // === ВАЛИДАЦИЯ ===

    public static Error InvalidOrganizerId =>
        Error.Validation("ActivityTemplates.InvalidOrganizerId", "Invalid organizer ID");

    public static Error InvalidOrganizerName =>
        Error.Validation("ActivityTemplates.InvalidOrganizerName", "Organizer name cannot be empty");

    public static Error InvalidTitle =>
        Error.Validation("ActivityTemplates.InvalidTitle", "Title cannot be empty");

    public static Error TitleTooShort(int minLength) =>
        Error.Validation("ActivityTemplates.TitleTooShort", $"Title must be at least {minLength} characters");

    public static Error TitleTooLong(int maxLength) =>
        Error.Validation("ActivityTemplates.TitleTooLong", $"Title cannot exceed {maxLength} characters");

    public static Error DescriptionTooLong(int maxLength) =>
        Error.Validation("ActivityTemplates.DescriptionTooLong", $"Description cannot exceed {maxLength} characters");

    public static Error InvalidCategoryId =>
        Error.Validation("ActivityTemplates.InvalidCategoryId", "Invalid category ID");

    public static Error LocationRequired =>
        Error.Validation("ActivityTemplates.LocationRequired", "Location is required");

    public static Error InvalidMaxParticipants =>
        Error.Validation("ActivityTemplates.InvalidMaxParticipants", "Max participants must be greater than 0");

    public static Error InvalidMinParticipants =>
        Error.Validation("ActivityTemplates.InvalidMinParticipants", "Min participants must be greater than 0");

    public static Error MinGreaterThanMax =>
        Error.Validation("ActivityTemplates.MinGreaterThanMax", "Min participants cannot exceed max participants");

    public static Error IconTooLong(int maxLength) =>
        Error.Validation("ActivityTemplates.IconTooLong", $"Icon cannot exceed {maxLength} characters");

    public static Error InvalidColor =>
        Error.Validation("ActivityTemplates.InvalidColor", "Invalid color format. Use HEX (e.g., #FF6B6B)");

    // === НЕ НАЙДЕНО ===

    public static Error NotFound(Guid templateId) =>
        Error.NotFound("ActivityTemplates.NotFound", $"Template with ID '{templateId}' was not found");

    public static Error ActivityRequired =>
        Error.Validation("ActivityTemplates.ActivityRequired", "Activity is required to create template");

    public static Error CategoryNotFound(int categoryId) =>
        Error.NotFound("Activities.CategoryNotFound", $"Category with ID '{categoryId}' was not found");

    // === КОНФЛИКТ ===

    public static Error AlreadyActive =>
        Error.Conflict("ActivityTemplates.AlreadyActive", "Template is already active");

    public static Error AlreadyInactive =>
        Error.Conflict("ActivityTemplates.AlreadyInactive", "Template is already inactive");

    // === БИЗНЕС-ЛОГИКА ===

    public static Error TemplateInactive =>
        Error.Problem("ActivityTemplates.Inactive", "Cannot modify inactive template");

    public static Error CannotDeleteWithActivities =>
        Error.Problem("ActivityTemplates.CannotDeleteWithActivities", "Cannot delete template used by activities");

    public static Error NotOwner =>
        Error.Forbidden("ActivityTemplates.NotOwner", "Only the organizer can modify this template");

    // === ОПЕРАЦИИ ===

    public static Error CreateFailed(string reason) =>
        Error.Failure("ActivityTemplates.CreateFailed", $"Failed to create template: {reason}");

    public static Error UpdateFailed(string reason) =>
        Error.Failure("ActivityTemplates.UpdateFailed", $"Failed to update template: {reason}");

    public static Error DeleteFailed(string reason) =>
        Error.Failure("ActivityTemplates.DeleteFailed", $"Failed to delete template: {reason}");

    public static Error InvalidOperation(string reason) =>
        Error.Problem("ActivityTemplates.InvalidOperation", reason);
}
