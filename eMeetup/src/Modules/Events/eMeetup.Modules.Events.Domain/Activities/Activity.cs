using System;
using System.Collections.Generic;
using System.Text;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Domain.ActivityCategories;
using eMeetup.Modules.Events.Domain.ActivityParticipants;
using eMeetup.Modules.Events.Domain.Templates;

namespace eMeetup.Modules.Events.Domain.Activities;

public sealed class Activity : Entity
{
    private readonly List<ActivityParticipant> _participants = new();

    // === IDENTITY ===
    public Guid Id { get; private set; }

    // === ORGANIZER SNAPSHOT ===
    public Guid OrganizerId { get; private set; }
    public string OrganizerName { get; private set; } = string.Empty;
    public string? OrganizerAvatarUrl { get; private set; }

    // === TEMPLATE REFERENCE ===
    public Guid? TemplateId { get; private set; }
    public ActivityTemplate? Template { get; private set; }

    // === CONTENT ===
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string? Icon { get; private set; }
    public string? Color { get; private set; }

    // === CATEGORY ===
    public int CategoryId { get; private set; }
    public ActivityCategory Category { get; private set; } = null!;

    // === LOCATION ===
    public Location Location { get; private set; } = null!;

    // === SCHEDULE ===
    public DateTimeOffset StartTime { get; private set; }
    public DateTimeOffset EndTime { get; private set; }

    // === CAPACITY ===
    public int? MaxParticipants { get; private set; }
    public int? MinParticipants { get; private set; }
    public int CurrentParticipantsCount { get; private set; }

    // === STATUS ===
    public ActivityStatus Status { get; private set; }
    public string? CancellationReason { get; private set; }

    // === VISIBILITY ===
    public bool IsPublic { get; private set; }
    public bool RequiresApproval { get; private set; }

    // === META ===
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    public DateTimeOffset? CancelledAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    // === NAVIGATION ===
    public IReadOnlyList<ActivityParticipant> Participants => _participants.AsReadOnly();

    private Activity() { } // EF Core

    private Activity(
        Guid id,
        Guid organizerId,
        string organizerName,
        string? organizerAvatarUrl,
        Guid? templateId,
        int categoryId,
        string title,
        string description,
        Location location,
        DateTimeOffset startTime,
        DateTimeOffset endTime,
        int? maxParticipants,
        int? minParticipants,
        bool isPublic,
        bool requiresApproval,
        string? icon,
        string? color)
    {
        Id = id;
        OrganizerId = organizerId;
        OrganizerName = organizerName.Trim();
        OrganizerAvatarUrl = organizerAvatarUrl;
        TemplateId = templateId;
        CategoryId = categoryId;
        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Location = location;
        StartTime = startTime;
        EndTime = endTime;
        MaxParticipants = maxParticipants;
        MinParticipants = minParticipants;
        CurrentParticipantsCount = 0;
        Status = ActivityStatus.Scheduled;
        IsPublic = isPublic;
        RequiresApproval = requiresApproval;
        Icon = icon;
        Color = color;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    // === FACTORY: Standalone ===

    public static Result<Activity> CreateStandalone(
        Guid organizerId,
        string organizerName,
        string? organizerAvatarUrl,
        int categoryId,
        string title,
        string description,
        Location location,
        DateTimeOffset startTime,
        DateTimeOffset endTime,
        int? maxParticipants = null,
        int? minParticipants = null,
        bool isPublic = true,
        bool requiresApproval = false,
        string? icon = null,
        string? color = null)
    {
        var validation = ValidateActivityData(
            organizerId, organizerName, categoryId, title, description,
            location, startTime, endTime, maxParticipants, minParticipants);

        if (validation.IsFailure)
            return Result.Failure<Activity>(validation.Error);

        var activity = new Activity(
            Guid.NewGuid(),
            organizerId,
            organizerName,
            organizerAvatarUrl,
            templateId: null,
            categoryId,
            title,
            description,
            location,
            startTime,
            endTime,
            maxParticipants,
            minParticipants,
            isPublic,
            requiresApproval,
            icon,
            color);

        activity.AddOrganizerAsParticipant();
        activity.Raise(new ActivityCreatedDomainEvent(activity.Id, organizerId));

        return Result.Success(activity);
    }

    // === FACTORY: From Template ===

    public static Result<Activity> CreateFromTemplate(
        Guid organizerId,
        string organizerName,
        string? organizerAvatarUrl,
        ActivityTemplate template,
        DateTimeOffset startTime,
        DateTimeOffset endTime,
        bool isPublic = true)
    {
        if (template is null)
            return Result.Failure<Activity>(ActivityErrors.TemplateRequired);

        if (!template.IsActive)
            return Result.Failure<Activity>(ActivityTemplateErrors.TemplateInactive);

        if (template.OrganizerId != organizerId)
            return Result.Failure<Activity>(ActivityTemplateErrors.NotOwner);

        var validation = ValidateActivityData(
            organizerId, organizerName, template.CategoryId, template.Title, template.Description,
            template.Location, startTime, endTime, template.MaxParticipants, template.MinParticipants);

        if (validation.IsFailure)
            return Result.Failure<Activity>(validation.Error);

        var activity = new Activity(
            Guid.NewGuid(),
            organizerId,
            organizerName,
            organizerAvatarUrl,
            templateId: template.Id,
            template.CategoryId,
            template.Title,
            template.Description,
            template.Location,
            startTime,
            endTime,
            template.MaxParticipants,
            template.MinParticipants,
            isPublic,
            requiresApproval: false,
            template.Icon,
            template.Color);

        activity.AddOrganizerAsParticipant();
        template.IncrementUsage();
        activity.Raise(new ActivityCreatedFromTemplateDomainEvent(activity.Id, organizerId, template.Id));

        return Result.Success(activity);
    }

    // === UPDATE ===

    public Result Update(
        string title,
        string description,
        int categoryId,
        Location location,
        DateTimeOffset startTime,
        DateTimeOffset endTime,
        int? maxParticipants = null,
        int? minParticipants = null,
        bool? isPublic = null,
        string? icon = null,
        string? color = null)
    {
        if (Status == ActivityStatus.Cancelled)
            return Result.Failure(ActivityErrors.CannotEditCancelled);

        if (Status == ActivityStatus.Completed)
            return Result.Failure(ActivityErrors.CannotEditCompleted);

        if (string.IsNullOrWhiteSpace(title))
            return Result.Failure(ActivityErrors.InvalidTitle);

        if (title.Trim().Length > 200)
            return Result.Failure(ActivityErrors.TitleTooLong(200));

        if (description?.Length > 5000)
            return Result.Failure(ActivityErrors.DescriptionTooLong(5000));

        if (categoryId <= 0)
            return Result.Failure(ActivityErrors.InvalidCategoryId);

        if (location is null)
            return Result.Failure(ActivityErrors.LocationRequired);

        if (startTime >= endTime)
            return Result.Failure(ActivityErrors.InvalidTimeRange);

        if (maxParticipants.HasValue && maxParticipants < 1)
            return Result.Failure(ActivityErrors.InvalidMaxParticipants);

        if (minParticipants.HasValue && minParticipants < 1)
            return Result.Failure(ActivityErrors.InvalidMinParticipants);

        if (minParticipants.HasValue && maxParticipants.HasValue && minParticipants > maxParticipants)
            return Result.Failure(ActivityErrors.MinGreaterThanMax);

        if (maxParticipants.HasValue && maxParticipants < CurrentParticipantsCount)
            return Result.Failure(ActivityErrors.MaxLessThanCurrent);

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        CategoryId = categoryId;
        Location = location;
        StartTime = startTime;
        EndTime = endTime;
        MaxParticipants = maxParticipants;
        MinParticipants = minParticipants;
        IsPublic = isPublic ?? IsPublic;
        Icon = icon;
        Color = color ?? Color;
        UpdatedAt = DateTimeOffset.UtcNow;

        Raise(new ActivityUpdatedDomainEvent(Id, OrganizerId));
        return Result.Success();
    }

    // === STATUS TRANSITIONS ===

    public Result Start()
    {
        if (Status != ActivityStatus.Scheduled)
            return Result.Failure(ActivityErrors.CannotStart);

        Status = ActivityStatus.InProgress;
        UpdatedAt = DateTimeOffset.UtcNow;
        Raise(new ActivityStartedDomainEvent(Id));
        return Result.Success();
    }

    public Result Complete()
    {
        if (Status == ActivityStatus.Completed)
            return Result.Failure(ActivityErrors.AlreadyCompleted);

        if (Status == ActivityStatus.Cancelled)
            return Result.Failure(ActivityErrors.CannotCompleteCancelled);

        Status = ActivityStatus.Completed;
        CompletedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
        Raise(new ActivityCompletedDomainEvent(Id));
        return Result.Success();
    }

    public Result Cancel(string reason)
    {
        if (Status == ActivityStatus.Cancelled)
            return Result.Failure(ActivityErrors.AlreadyCancelled);

        if (Status == ActivityStatus.Completed)
            return Result.Failure(ActivityErrors.CannotCancelCompleted);

        if (string.IsNullOrWhiteSpace(reason))
            return Result.Failure(ActivityErrors.CancellationReasonRequired);

        if (reason.Length > 1000)
            return Result.Failure(ActivityErrors.CancellationReasonTooLong(1000));

        Status = ActivityStatus.Cancelled;
        CancellationReason = reason.Trim();
        CancelledAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
        Raise(new ActivityCancelledDomainEvent(Id, reason));
        return Result.Success();
    }

    public Result Postpone(DateTimeOffset newStartTime, DateTimeOffset newEndTime, string? reason = null)
    {
        if (Status != ActivityStatus.Scheduled)
            return Result.Failure(ActivityErrors.CannotPostpone);

        if (newStartTime >= newEndTime)
            return Result.Failure(ActivityErrors.InvalidTimeRange);

        StartTime = newStartTime;
        EndTime = newEndTime;
        Status = ActivityStatus.Postponed;
        UpdatedAt = DateTimeOffset.UtcNow;
        Raise(new ActivityPostponedDomainEvent(Id, newStartTime, newEndTime, reason));
        return Result.Success();
    }

    // === PARTICIPANTS ===

    public Result<ActivityParticipant> AddParticipant(
        Guid userId,
        string displayName,
        string? avatarUrl)
    {
        if (Status == ActivityStatus.Cancelled)
            return Result.Failure<ActivityParticipant>(ActivityParticipantErrors.ActivityCancelled);

        if (Status == ActivityStatus.Completed)
            return Result.Failure<ActivityParticipant>(ActivityParticipantErrors.ActivityCompleted);

        if (userId == OrganizerId)
            return Result.Failure<ActivityParticipant>(ActivityParticipantErrors.CannotJoinOwnActivity);

        if (_participants.Any(p => p.UserId == userId))
            return Result.Failure<ActivityParticipant>(ActivityParticipantErrors.AlreadyExists);

        var isFull = IsFull();

        var participantResult = ActivityParticipant.Create(
            activityId: Id,
            userId: userId,
            displayName: displayName,
            avatarUrl: avatarUrl,
            role: ParticipantRole.Participant);

        if (participantResult.IsFailure)
            return Result.Failure<ActivityParticipant>(participantResult.Error);

        var participant = participantResult.Value;

        if (isFull)
        {
            participant.MoveToWaitlist();
        }
        else if (RequiresApproval)
        {
            // Pending — организатор должен одобрить
        }
        else
        {
            var acceptResult = participant.Accept();
            if (acceptResult.IsFailure)
                return Result.Failure<ActivityParticipant>(acceptResult.Error);

            CurrentParticipantsCount++;
        }

        _participants.Add(participant);
        Raise(new ActivityParticipantAddedDomainEvent(Id, userId));

        return Result.Success(participant);
    }

    public Result RemoveParticipant(Guid userId, string? reason = null)
    {
        var participant = _participants.FirstOrDefault(p => p.UserId == userId);
        if (participant is null)
            return Result.Failure(ActivityParticipantErrors.NotFoundByUser(Id, userId));

        if (participant.IsOrganizer)
            return Result.Failure(ActivityParticipantErrors.OrganizerCannotCancel);

        var cancelResult = participant.Cancel(reason);
        if (cancelResult.IsFailure)
            return cancelResult;

        CurrentParticipantsCount = _participants.Count(p => p.HasAccepted);

        // Если есть waitlist — повышаем первого
        PromoteFromWaitlist();

        UpdatedAt = DateTimeOffset.UtcNow;
        Raise(new ActivityParticipantRemovedDomainEvent(Id, userId));

        return Result.Success();
    }

    public Result UpdateParticipantRsvp(Guid userId, RsvpStatus newStatus, string? message = null)
    {
        var participant = _participants.FirstOrDefault(p => p.UserId == userId);
        if (participant is null)
            return Result.Failure(ActivityParticipantErrors.NotFoundByUser(Id, userId));

        var result = newStatus switch
        {
            RsvpStatus.Accepted => participant.Accept(message),
            RsvpStatus.Declined => participant.Decline(message),
            RsvpStatus.Maybe => participant.MarkAsMaybe(message),
            RsvpStatus.Cancelled => participant.Cancel(message),
            _ => Result.Failure(ActivityParticipantErrors.InvalidOperation("Unsupported RSVP status"))
        };

        if (result.IsSuccess)
        {
            CurrentParticipantsCount = _participants.Count(p => p.HasAccepted);
            Raise(new ActivityParticipantRsvpChangedDomainEvent(Id, userId, newStatus));

            // Если кто-то отменил — повышаем из waitlist
            if (newStatus == RsvpStatus.Cancelled || newStatus == RsvpStatus.Declined)
            {
                PromoteFromWaitlist();
            }
        }

        return result;
    }

    public Result MarkAttendance(Guid userId, AttendanceStatus status, string? note = null)
    {
        var participant = _participants.FirstOrDefault(p => p.UserId == userId);
        if (participant is null)
            return Result.Failure(ActivityParticipantErrors.NotFoundByUser(Id, userId));

        if (Status != ActivityStatus.InProgress && Status != ActivityStatus.Completed)
            return Result.Failure(ActivityErrors.CannotMarkAttendance);

        return status switch
        {
            AttendanceStatus.Attended => participant.MarkAsAttended(note),
            AttendanceStatus.NoShow => participant.MarkAsNoShow(note),
            AttendanceStatus.Late => participant.MarkAsLate(note),
            AttendanceStatus.LeftEarly => participant.MarkAsLeftEarly(note),
            _ => Result.Failure(ActivityParticipantErrors.InvalidOperation("Unsupported attendance status"))
        };
    }

    public Result ApproveParticipant(Guid userId)
    {
        if (!RequiresApproval)
            return Result.Failure(ActivityErrors.ApprovalNotRequired);

        var participant = _participants.FirstOrDefault(p => p.UserId == userId);
        if (participant is null)
            return Result.Failure(ActivityParticipantErrors.NotFoundByUser(Id, userId));

        if (IsFull())
        {
            var waitlistResult = participant.MoveToWaitlist();
            if (waitlistResult.IsFailure)
                return waitlistResult;
        }
        else
        {
            var acceptResult = participant.Accept();
            if (acceptResult.IsFailure)
                return acceptResult;

            CurrentParticipantsCount++;
        }

        UpdatedAt = DateTimeOffset.UtcNow;
        Raise(new ActivityParticipantApprovedDomainEvent(Id, userId));
        return Result.Success();
    }

    public Result PromoteToCoOrganizer(Guid userId)
    {
        var participant = _participants.FirstOrDefault(p => p.UserId == userId);
        if (participant is null)
            return Result.Failure(ActivityParticipantErrors.NotFoundByUser(Id, userId));

        var result = participant.PromoteToCoOrganizer();
        if (result.IsFailure)
            return result;

        UpdatedAt = DateTimeOffset.UtcNow;
        Raise(new ActivityParticipantPromotedDomainEvent(Id, userId));
        return Result.Success();
    }

    // === SNAPSHOT SYNC ===

    public Result UpdateOrganizerSnapshot(string organizerName, string? avatarUrl)
    {
        if (string.IsNullOrWhiteSpace(organizerName))
            return Result.Failure(ActivityErrors.InvalidOrganizerName);

        OrganizerName = organizerName.Trim();
        OrganizerAvatarUrl = avatarUrl;
        return Result.Success();
    }

    // === CHECKS ===

    public int GetAcceptedCount() => _participants.Count(p => p.HasAccepted);
    public int GetWaitlistCount() => _participants.Count(p => p.IsWaitlisted);
    public int GetMaybeCount() => _participants.Count(p => p.RsvpStatus == RsvpStatus.Maybe);
    public int GetPendingCount() => _participants.Count(p => p.IsPending);

    public bool IsFull() => MaxParticipants.HasValue && GetAcceptedCount() >= MaxParticipants.Value;
    public bool HasParticipant(Guid userId) => _participants.Any(p => p.UserId == userId);
    public bool IsOrganizer(Guid userId) => OrganizerId == userId;
    public bool CanBeJoined() => Status == ActivityStatus.Scheduled && !IsFull();
    public bool CanBeCancelledBy(Guid userId) => IsOrganizer(userId) && Status is ActivityStatus.Scheduled or ActivityStatus.InProgress;
    public bool CanBeEditedBy(Guid userId) => IsOrganizer(userId) && Status is ActivityStatus.Scheduled or ActivityStatus.Postponed;

    // === PRIVATE ===

    private void AddOrganizerAsParticipant()
    {
        var organizerParticipant = ActivityParticipant.Create(
            activityId: Id,
            userId: OrganizerId,
            displayName: OrganizerName,
            avatarUrl: OrganizerAvatarUrl,
            role: ParticipantRole.Organizer);

        if (organizerParticipant.IsSuccess)
        {
            _participants.Add(organizerParticipant.Value);
            CurrentParticipantsCount = 1;
        }
    }

    private void PromoteFromWaitlist()
    {
        if (IsFull()) return;

        var nextInLine = _participants
            .Where(p => p.IsWaitlisted)
            .OrderBy(p => p.JoinedAt)
            .FirstOrDefault();

        if (nextInLine is not null)
        {
            var acceptResult = nextInLine.Accept();
            if (acceptResult.IsSuccess)
            {
                CurrentParticipantsCount = _participants.Count(p => p.HasAccepted);
                Raise(new ActivityParticipantPromotedFromWaitlistDomainEvent(Id, nextInLine.UserId));
            }
        }
    }

    private static Result ValidateActivityData(
        Guid organizerId,
        string organizerName,
        int categoryId,
        string title,
        string description,
        Location location,
        DateTimeOffset startTime,
        DateTimeOffset endTime,
        int? maxParticipants,
        int? minParticipants)
    {
        if (organizerId == Guid.Empty)
            return Result.Failure(ActivityErrors.InvalidOrganizerId);

        if (string.IsNullOrWhiteSpace(organizerName))
            return Result.Failure(ActivityErrors.InvalidOrganizerName);

        if (organizerName.Length > 100)
            return Result.Failure(ActivityErrors.OrganizerNameTooLong(100));

        if (categoryId <= 0)
            return Result.Failure(ActivityErrors.InvalidCategoryId);

        if (string.IsNullOrWhiteSpace(title))
            return Result.Failure(ActivityErrors.InvalidTitle);

        if (title.Trim().Length < 3)
            return Result.Failure(ActivityErrors.TitleTooShort(3));

        if (title.Trim().Length > 200)
            return Result.Failure(ActivityErrors.TitleTooLong(200));

        if (description?.Length > 5000)
            return Result.Failure(ActivityErrors.DescriptionTooLong(5000));

        if (location is null)
            return Result.Failure(ActivityErrors.LocationRequired);

        if (startTime >= endTime)
            return Result.Failure(ActivityErrors.InvalidTimeRange);

        if (startTime < DateTimeOffset.UtcNow.AddMinutes(-5))
            return Result.Failure(ActivityErrors.StartTimeInPast);

        if (maxParticipants.HasValue && maxParticipants < 1)
            return Result.Failure(ActivityErrors.InvalidMaxParticipants);

        if (minParticipants.HasValue && minParticipants < 1)
            return Result.Failure(ActivityErrors.InvalidMinParticipants);

        if (minParticipants.HasValue && maxParticipants.HasValue && minParticipants > maxParticipants)
            return Result.Failure(ActivityErrors.MinGreaterThanMax);

        return Result.Success();
    }

    public override string ToString() => Title;
}

