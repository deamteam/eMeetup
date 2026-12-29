using eMeetup.Common.Domain;

namespace eMeetup.Modules.Events.Domain.ActivityParticipants;

public static class ActivityParticipantErrors
{
    // === ВАЛИДАЦИЯ ===

    public static Error InvalidActivityId =>
        Error.Validation("ActivityParticipants.InvalidActivityId", "Invalid activity ID");

    public static Error InvalidUserId =>
        Error.Validation("ActivityParticipants.InvalidUserId", "Invalid user ID");

    public static Error InvalidDisplayName =>
        Error.Validation("ActivityParticipants.InvalidDisplayName", "Display name cannot be empty");

    public static Error DisplayNameTooLong(int maxLength) =>
        Error.Validation("ActivityParticipants.DisplayNameTooLong", $"Display name cannot exceed {maxLength} characters");

    public static Error InvalidRole =>
        Error.Validation("ActivityParticipants.InvalidRole", "Invalid participant role");

    public static Error InvalidPlusOneCount =>
        Error.Validation("ActivityParticipants.InvalidPlusOneCount", "Plus one count must be between 0 and 5");

    // === НЕ НАЙДЕНО ===

    public static Error NotFound(Guid participantId) =>
        Error.NotFound("ActivityParticipants.NotFound", $"Participant with ID '{participantId}' was not found");

    public static Error NotFoundByUser(Guid activityId, Guid userId) =>
        Error.NotFound("ActivityParticipants.NotFoundByUser", $"User '{userId}' is not a participant of activity '{activityId}'");

    // === КОНФЛИКТ ===

    public static Error AlreadyExists =>
        Error.Conflict("ActivityParticipants.AlreadyExists", "User is already a participant");

    public static Error AlreadyAccepted =>
        Error.Conflict("ActivityParticipants.AlreadyAccepted", "RSVP is already accepted");

    public static Error AlreadyDeclined =>
        Error.Conflict("ActivityParticipants.AlreadyDeclined", "RSVP is already declined");

    public static Error AlreadyMaybe =>
        Error.Conflict("ActivityParticipants.AlreadyMaybe", "RSVP is already set to maybe");

    public static Error AlreadyWaitlisted =>
        Error.Conflict("ActivityParticipants.AlreadyWaitlisted", "Participant is already on the waitlist");

    public static Error AlreadyCancelled =>
        Error.Conflict("ActivityParticipants.AlreadyCancelled", "Participation is already cancelled");

    public static Error AlreadyAttended =>
        Error.Conflict("ActivityParticipants.AlreadyAttended", "Attendance already marked as attended");

    public static Error AlreadyNoShow =>
        Error.Conflict("ActivityParticipants.AlreadyNoShow", "Attendance already marked as no-show");

    public static Error AlreadyLate =>
        Error.Conflict("ActivityParticipants.AlreadyLate", "Attendance already marked as late");

    public static Error AlreadyLeftEarly =>
        Error.Conflict("ActivityParticipants.AlreadyLeftEarly", "Attendance already marked as left early");

    public static Error AlreadyOrganizer =>
        Error.Conflict("ActivityParticipants.AlreadyOrganizer", "Participant is already the organizer");

    public static Error AlreadyCoOrganizer =>
        Error.Conflict("ActivityParticipants.AlreadyCoOrganizer", "Participant is already a co-organizer");

    public static Error SameRole =>
        Error.Conflict("ActivityParticipants.SameRole", "Participant already has this role");

    // === БИЗНЕС-ЛОГИКА ===

    public static Error CannotChangeAfterCancellation =>
        Error.Problem("ActivityParticipants.CannotChangeAfterCancellation", "Cannot change RSVP after cancellation");

    public static Error CannotMarkAttendanceForNonAccepted =>
        Error.Problem("ActivityParticipants.CannotMarkAttendanceForNonAccepted", "Cannot mark attendance for a participant who hasn't accepted");

    public static Error OrganizerCannotCancel =>
        Error.Problem("ActivityParticipants.OrganizerCannotCancel", "Organizer cannot cancel their participation");

    public static Error CannotDemoteOrganizer =>
        Error.Problem("ActivityParticipants.CannotDemoteOrganizer", "Cannot demote organizer to another role");

    public static Error ActivityFull =>
        Error.Problem("ActivityParticipants.ActivityFull", "Activity has reached maximum participants");

    public static Error ActivityCancelled =>
        Error.Problem("ActivityParticipants.ActivityCancelled", "Cannot join a cancelled activity");

    public static Error ActivityCompleted =>
        Error.Problem("ActivityParticipants.ActivityCompleted", "Cannot join a completed activity");

    public static Error CannotJoinOwnActivity =>
        Error.Problem("ActivityParticipants.CannotJoinOwnActivity", "You are already the organizer");

    public static Error TooManyParticipants =>
        Error.Problem("ActivityParticipants.TooManyParticipants", "Maximum participants exceeded");

    // === ОПЕРАЦИИ ===

    public static Error CreateFailed(string reason) =>
        Error.Failure("ActivityParticipants.CreateFailed", $"Failed to create participant: {reason}");

    public static Error UpdateFailed(string reason) =>
        Error.Failure("ActivityParticipants.UpdateFailed", $"Failed to update participant: {reason}");

    public static Error DeleteFailed(string reason) =>
        Error.Failure("ActivityParticipants.DeleteFailed", $"Failed to delete participant: {reason}");

    public static Error InvalidOperation(string reason) =>
        Error.Problem("ActivityParticipants.InvalidOperation", reason);
}
