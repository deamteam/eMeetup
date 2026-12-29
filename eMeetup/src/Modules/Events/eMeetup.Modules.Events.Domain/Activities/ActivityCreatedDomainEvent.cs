using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Domain.Activities;

namespace eMeetup.Modules.Events.Domain.Activities;

public sealed class ActivityCreatedDomainEvent(Guid activityId, Guid organizerId) : DomainEvent
{
    public Guid ActivityId { get; init; } = activityId;
    public Guid OrganizerId { get; init; } = organizerId;
}

public sealed class ActivityCreatedFromTemplateDomainEvent(
    Guid activityId, Guid organizerId, Guid templateId) : DomainEvent
{
    public Guid ActivityId { get; init; } = activityId;
    public Guid OrganizerId { get; init; } = organizerId;
    public Guid TemplateId { get; init; } = templateId;
}

public sealed class ActivityUpdatedDomainEvent(Guid activityId, Guid organizerId) : DomainEvent
{
    public Guid ActivityId { get; init; } = activityId;
    public Guid OrganizerId { get; init; } = organizerId;
}

public sealed class ActivityStartedDomainEvent(Guid activityId) : DomainEvent
{
    public Guid ActivityId { get; init; } = activityId;
}

public sealed class ActivityCompletedDomainEvent(Guid activityId) : DomainEvent
{
    public Guid ActivityId { get; init; } = activityId;
}

public sealed class ActivityCancelledDomainEvent(Guid activityId, string reason) : DomainEvent
{
    public Guid ActivityId { get; init; } = activityId;
    public string OrganizerId { get; init; } = reason;
}

public sealed class ActivityPostponedDomainEvent(
    Guid activityId, DateTimeOffset newStart, DateTimeOffset newEnd, string? reason) : DomainEvent
{
    public Guid ActivityId { get; init; } = activityId;
    public DateTimeOffset NewStart { get; init; } = newStart;
    public DateTimeOffset NewEnd { get; init; } = newEnd;
    public string? Reason { get; init; } = reason;
}

public sealed class ActivityParticipantAddedDomainEvent(Guid activityId, Guid userId) : DomainEvent
{
    public Guid ActivityId { get; init; } = activityId;
    public Guid UserId { get; init; } = userId;
}

public sealed class ActivityParticipantRemovedDomainEvent(Guid activityId, Guid userId) : DomainEvent
{
    public Guid ActivityId { get; init; } = activityId;
    public Guid UserId { get; init; } = userId;
}

public sealed class ActivityParticipantRsvpChangedDomainEvent(
    Guid activityId, Guid userId, RsvpStatus newStatus) : DomainEvent
{
    public Guid ActivityId { get; init; } = activityId;
    public Guid UserId { get; init; } = userId;
    public RsvpStatus NewStatus { get; init; } = newStatus;
}

public sealed class ActivityParticipantApprovedDomainEvent(Guid activityId, Guid userId) : DomainEvent
{
    public Guid ActivityId { get; init; } = activityId;
    public Guid UserId { get; init; } = userId;
}

public sealed class ActivityParticipantPromotedDomainEvent(Guid activityId, Guid userId) : DomainEvent
{
    public Guid ActivityId { get; init; } = activityId;
    public Guid UserId { get; init; } = userId;
}

public sealed class ActivityParticipantPromotedFromWaitlistDomainEvent(Guid activityId, Guid userId) : DomainEvent
{
    public Guid ActivityId { get; init; } = activityId;
    public Guid UserId { get; init; } = userId;
}
