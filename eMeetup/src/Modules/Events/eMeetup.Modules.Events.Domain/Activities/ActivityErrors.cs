using eMeetup.Common.Domain;

namespace eMeetup.Modules.Events.Domain.Activities;

public static class ActivityErrors
{
    // === ВАЛИДАЦИЯ ===

    public static Error InvalidOrganizerId =>
        Error.Validation("Activities.InvalidOrganizerId", "Invalid organizer ID");

    public static Error InvalidOrganizerName =>
        Error.Validation("Activities.InvalidOrganizerName", "Organizer name cannot be empty");

    public static Error OrganizerNameTooLong(int maxLength) =>
        Error.Validation("Activities.OrganizerNameTooLong", $"Organizer name cannot exceed {maxLength} characters");

    public static Error InvalidTitle =>
        Error.Validation("Activities.InvalidTitle", "Title cannot be empty");

    public static Error TitleTooShort(int minLength) =>
        Error.Validation("Activities.TitleTooShort", $"Title must be at least {minLength} characters");

    public static Error TitleTooLong(int maxLength) =>
        Error.Validation("Activities.TitleTooLong", $"Title cannot exceed {maxLength} characters");

    public static Error DescriptionTooLong(int maxLength) =>
        Error.Validation("Activities.DescriptionTooLong", $"Description cannot exceed {maxLength} characters");

    public static Error InvalidCategoryId =>
        Error.Validation("Activities.InvalidCategoryId", "Invalid category ID");

    public static Error LocationRequired =>
        Error.Validation("Activities.LocationRequired", "Location is required");

    public static Error InvalidTimeRange =>
        Error.Validation("Activities.InvalidTimeRange", "Start time must be before end time");

    public static Error StartTimeInPast =>
        Error.Validation("Activities.StartTimeInPast", "Start time cannot be in the past");

    public static Error InvalidMaxParticipants =>
        Error.Validation("Activities.InvalidMaxParticipants", "Max participants must be greater than 0");

    public static Error InvalidMinParticipants =>
        Error.Validation("Activities.InvalidMinParticipants", "Min participants must be greater than 0");

    public static Error MinGreaterThanMax =>
        Error.Validation("Activities.MinGreaterThanMax", "Min participants cannot exceed max participants");

    public static Error MaxLessThanCurrent =>
        Error.Validation("Activities.MaxLessThanCurrent", "Max participants cannot be less than current");

    public static Error CancellationReasonRequired =>
        Error.Validation("Activities.CancellationReasonRequired", "Cancellation reason is required");

    public static Error CancellationReasonTooLong(int maxLength) =>
        Error.Validation("Activities.CancellationReasonTooLong", $"Cancellation reason cannot exceed {maxLength} characters");

    // === НЕ НАЙДЕНО ===

    public static Error NotFound(Guid activityId) =>
        Error.NotFound("Activities.NotFound", $"Activity with ID '{activityId}' was not found");

    public static Error TemplateRequired =>
        Error.Validation("Activities.TemplateRequired", "Template is required");

    public static Error CategoryNotFound(int categoryId) =>
        Error.NotFound("Activities.CategoryNotFound", $"Category with ID '{categoryId}' was not found");

    // === КОНФЛИКТ ===

    public static Error AlreadyCancelled =>
        Error.Conflict("Activities.AlreadyCancelled", "Activity is already cancelled");

    public static Error AlreadyCompleted =>
        Error.Conflict("Activities.AlreadyCompleted", "Activity is already completed");

    // === БИЗНЕС-ЛОГИКА ===

    public static Error CannotEditCancelled =>
        Error.Problem("Activities.CannotEditCancelled", "Cannot edit cancelled activity");

    public static Error CannotEditCompleted =>
        Error.Problem("Activities.CannotEditCompleted", "Cannot edit completed activity");

    public static Error CannotStart =>
        Error.Problem("Activities.CannotStart", "Activity can only be started from Scheduled status");

    public static Error CannotCancelCompleted =>
        Error.Problem("Activities.CannotCancelCompleted", "Cannot cancel completed activity");

    public static Error CannotPostpone =>
        Error.Problem("Activities.CannotPostpone", "Activity can only be postponed from Scheduled status");

    public static Error CannotCompleteCancelled =>
        Error.Problem("Activities.CannotComplete", "Cannot complete from Cancelled status");

    public static Error CannotMarkAttendance =>
        Error.Problem("Activities.CannotMarkAttendance", "Attendance can only be marked for InProgress or Completed activities");

    public static Error ApprovalNotRequired =>
        Error.Problem("Activities.ApprovalNotRequired", "This activity does not require approval");

    public static Error NotOwner =>
        Error.Forbidden("Activities.NotOwner", "Only the organizer can perform this action");

    public static Error ActivityFull =>
        Error.Problem("Activities.Full", "Activity has reached maximum participants");

    public static Error ActivityCancelled =>
        Error.Problem("Activities.Cancelled", "Activity is cancelled");

    public static Error ActivityCompleted =>
        Error.Problem("Activities.Completed", "Activity is completed");

    // === ОПЕРАЦИИ ===

    public static Error CreateFailed(string reason) =>
        Error.Failure("Activities.CreateFailed", $"Failed to create activity: {reason}");

    public static Error UpdateFailed(string reason) =>
        Error.Failure("Activities.UpdateFailed", $"Failed to update activity: {reason}");

    public static Error DeleteFailed(string reason) =>
        Error.Failure("Activities.DeleteFailed", $"Failed to delete activity: {reason}");

    public static Error InvalidOperation(string reason) =>
        Error.Problem("Activities.InvalidOperation", reason);
}
