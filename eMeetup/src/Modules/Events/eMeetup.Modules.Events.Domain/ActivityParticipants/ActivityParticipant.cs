using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Domain.Activities;

namespace eMeetup.Modules.Events.Domain.ActivityParticipants;

public sealed class ActivityParticipant : Entity
{
    // === IDENTITY ===
    public Guid Id { get; private set; }

    // === RELATIONSHIPS ===
    public Guid ActivityId { get; private set; }
    public Activity Activity { get; private set; } = null!;

    // === USER SNAPSHOT (денормализация) ===
    public Guid UserId { get; private set; }
    public string UserDisplayName { get; private set; } = string.Empty;
    public string? UserAvatarUrl { get; private set; }

    // === RSVP ===
    public RsvpStatus RsvpStatus { get; private set; }
    public ParticipantRole Role { get; private set; }
    public string? Message { get; private set; }
    public int? PlusOneCount { get; private set; }

    // === ATTENDANCE ===
    public AttendanceStatus AttendanceStatus { get; private set; }
    public DateTimeOffset? CheckedInAt { get; private set; }
    public string? AttendanceNote { get; private set; }

    // === TIMESTAMPS ===
    public DateTimeOffset JoinedAt { get; private set; }
    public DateTimeOffset? RespondedAt { get; private set; }
    public DateTimeOffset? CancelledAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    // === EF CORE ===
    private ActivityParticipant() { }

    private ActivityParticipant(
        Guid id,
        Guid activityId,
        Guid userId,
        string displayName,
        string? avatarUrl,
        ParticipantRole role)
    {
        Id = id;
        ActivityId = activityId;
        UserId = userId;
        UserDisplayName = displayName.Trim();
        UserAvatarUrl = avatarUrl;
        Role = role;
        RsvpStatus = role == ParticipantRole.Organizer
            ? RsvpStatus.Accepted
            : RsvpStatus.Pending;
        AttendanceStatus = AttendanceStatus.Unknown;
        JoinedAt = DateTimeOffset.UtcNow;

        if (role == ParticipantRole.Organizer)
            RespondedAt = DateTimeOffset.UtcNow;
    }

    // === FACTORY ===

    public static Result<ActivityParticipant> Create(
        Guid activityId,
        Guid userId,
        string displayName,
        string? avatarUrl,
        ParticipantRole role = ParticipantRole.Participant)
    {
        if (activityId == Guid.Empty)
            return Result.Failure<ActivityParticipant>(ActivityParticipantErrors.InvalidActivityId);

        if (userId == Guid.Empty)
            return Result.Failure<ActivityParticipant>(ActivityParticipantErrors.InvalidUserId);

        if (string.IsNullOrWhiteSpace(displayName))
            return Result.Failure<ActivityParticipant>(ActivityParticipantErrors.InvalidDisplayName);

        if (displayName.Length > 100)
            return Result.Failure<ActivityParticipant>(ActivityParticipantErrors.DisplayNameTooLong(100));

        if (!Enum.IsDefined(typeof(ParticipantRole), role))
            return Result.Failure<ActivityParticipant>(ActivityParticipantErrors.InvalidRole);

        var participant = new ActivityParticipant(
            Guid.NewGuid(),
            activityId,
            userId,
            displayName,
            avatarUrl,
            role);

        return Result.Success(participant);
    }

    // === RSVP ===

    public Result Accept(string? message = null, int? plusOneCount = null)
    {
        if (RsvpStatus == RsvpStatus.Accepted)
            return Result.Failure(ActivityParticipantErrors.AlreadyAccepted);

        if (RsvpStatus == RsvpStatus.Cancelled)
            return Result.Failure(ActivityParticipantErrors.CannotChangeAfterCancellation);

        if (plusOneCount.HasValue && (plusOneCount < 0 || plusOneCount > 5))
            return Result.Failure(ActivityParticipantErrors.InvalidPlusOneCount);

        RsvpStatus = RsvpStatus.Accepted;
        Message = message?.Trim();
        PlusOneCount = plusOneCount;
        RespondedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    public Result Decline(string? message = null)
    {
        if (RsvpStatus == RsvpStatus.Declined)
            return Result.Failure(ActivityParticipantErrors.AlreadyDeclined);

        if (RsvpStatus == RsvpStatus.Cancelled)
            return Result.Failure(ActivityParticipantErrors.CannotChangeAfterCancellation);

        RsvpStatus = RsvpStatus.Declined;
        Message = message?.Trim();
        RespondedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    public Result MarkAsMaybe(string? message = null)
    {
        if (RsvpStatus == RsvpStatus.Maybe)
            return Result.Failure(ActivityParticipantErrors.AlreadyMaybe);

        if (RsvpStatus == RsvpStatus.Cancelled)
            return Result.Failure(ActivityParticipantErrors.CannotChangeAfterCancellation);

        RsvpStatus = RsvpStatus.Maybe;
        Message = message?.Trim();
        RespondedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    public Result MoveToWaitlist()
    {
        if (RsvpStatus == RsvpStatus.Waitlisted)
            return Result.Failure(ActivityParticipantErrors.AlreadyWaitlisted);

        RsvpStatus = RsvpStatus.Waitlisted;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    public Result Cancel(string? reason = null)
    {
        if (RsvpStatus == RsvpStatus.Cancelled)
            return Result.Failure(ActivityParticipantErrors.AlreadyCancelled);

        if (Role == ParticipantRole.Organizer)
            return Result.Failure(ActivityParticipantErrors.OrganizerCannotCancel);

        RsvpStatus = RsvpStatus.Cancelled;
        Message = reason?.Trim();
        CancelledAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    // === ATTENDANCE ===

    public Result MarkAsAttended(string? note = null)
    {
        if (AttendanceStatus == AttendanceStatus.Attended)
            return Result.Failure(ActivityParticipantErrors.AlreadyAttended);

        if (RsvpStatus != RsvpStatus.Accepted)
            return Result.Failure(ActivityParticipantErrors.CannotMarkAttendanceForNonAccepted);

        AttendanceStatus = AttendanceStatus.Attended;
        CheckedInAt = DateTimeOffset.UtcNow;
        AttendanceNote = note?.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    public Result MarkAsNoShow(string? note = null)
    {
        if (AttendanceStatus == AttendanceStatus.NoShow)
            return Result.Failure(ActivityParticipantErrors.AlreadyNoShow);

        if (RsvpStatus != RsvpStatus.Accepted)
            return Result.Failure(ActivityParticipantErrors.CannotMarkAttendanceForNonAccepted);

        AttendanceStatus = AttendanceStatus.NoShow;
        AttendanceNote = note?.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    public Result MarkAsLate(string? note = null)
    {
        if (AttendanceStatus == AttendanceStatus.Late)
            return Result.Failure(ActivityParticipantErrors.AlreadyLate);

        if (RsvpStatus != RsvpStatus.Accepted)
            return Result.Failure(ActivityParticipantErrors.CannotMarkAttendanceForNonAccepted);

        AttendanceStatus = AttendanceStatus.Late;
        CheckedInAt = DateTimeOffset.UtcNow;
        AttendanceNote = note?.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    public Result MarkAsLeftEarly(string? note = null)
    {
        if (AttendanceStatus == AttendanceStatus.LeftEarly)
            return Result.Failure(ActivityParticipantErrors.AlreadyLeftEarly);

        if (RsvpStatus != RsvpStatus.Accepted)
            return Result.Failure(ActivityParticipantErrors.CannotMarkAttendanceForNonAccepted);

        AttendanceStatus = AttendanceStatus.LeftEarly;
        AttendanceNote = note?.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    // === ROLE ===

    public Result ChangeRole(ParticipantRole newRole)
    {
        if (!Enum.IsDefined(typeof(ParticipantRole), newRole))
            return Result.Failure(ActivityParticipantErrors.InvalidRole);

        if (Role == ParticipantRole.Organizer && newRole != ParticipantRole.Organizer)
            return Result.Failure(ActivityParticipantErrors.CannotDemoteOrganizer);

        if (Role == newRole)
            return Result.Failure(ActivityParticipantErrors.SameRole);

        Role = newRole;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    public Result PromoteToCoOrganizer()
    {
        if (Role == ParticipantRole.Organizer)
            return Result.Failure(ActivityParticipantErrors.AlreadyOrganizer);

        if (Role == ParticipantRole.CoOrganizer)
            return Result.Failure(ActivityParticipantErrors.AlreadyCoOrganizer);

        Role = ParticipantRole.CoOrganizer;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    // === SNAPSHOT ===

    public Result UpdateUserSnapshot(string displayName, string? avatarUrl)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            return Result.Failure(ActivityParticipantErrors.InvalidDisplayName);

        if (displayName.Length > 100)
            return Result.Failure(ActivityParticipantErrors.DisplayNameTooLong(100));

        UserDisplayName = displayName.Trim();
        UserAvatarUrl = avatarUrl;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    // === CHECKS ===

    public bool IsOrganizer => Role == ParticipantRole.Organizer;
    public bool IsCoOrganizer => Role == ParticipantRole.CoOrganizer;
    public bool IsParticipant => Role == ParticipantRole.Participant;

    public bool HasAccepted => RsvpStatus == RsvpStatus.Accepted;
    public bool HasDeclined => RsvpStatus == RsvpStatus.Declined;
    public bool HasCancelled => RsvpStatus == RsvpStatus.Cancelled;
    public bool IsPending => RsvpStatus == RsvpStatus.Pending;
    public bool IsWaitlisted => RsvpStatus == RsvpStatus.Waitlisted;

    public bool HasAttended => AttendanceStatus == AttendanceStatus.Attended;
    public bool IsNoShow => AttendanceStatus == AttendanceStatus.NoShow;

    public bool CanParticipate()
        => RsvpStatus == RsvpStatus.Accepted && AttendanceStatus != AttendanceStatus.NoShow;

    public bool CanBePromoted()
        => HasAccepted && Role is ParticipantRole.Participant or ParticipantRole.Guest;

    public int GetEffectiveParticipantCount()
        => RsvpStatus != RsvpStatus.Accepted ? 0 : 1 + (PlusOneCount ?? 0);

    public override string ToString() => $"{UserDisplayName} ({RsvpStatus})";
}
