using System;
using System.Collections.Generic;
using System.Text;

namespace eMeetup.Modules.Events.Application.Activities.Queries.Common;

public sealed record ActivityResponse
{
    public Guid Id { get; init; }
    public Guid OrganizerId { get; init; }
    public string OrganizerName { get; init; } = string.Empty;
    public string? OrganizerAvatarUrl { get; init; }
    public Guid? TemplateId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string? Icon { get; init; }
    public string? Color { get; init; }
    public int CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;

    public LocationResponse Location { get; init; } = new();

    public DateTimeOffset StartTime { get; init; }
    public DateTimeOffset EndTime { get; init; }
    public int? MaxParticipants { get; init; }
    public int? MinParticipants { get; init; }
    public int CurrentParticipantsCount { get; init; }
    public int AcceptedCount { get; init; }
    public int WaitlistCount { get; init; }
    public int MaybeCount { get; init; }
    public int PendingCount { get; init; }
    public bool IsFull { get; init; }
    public int Status { get; init; }
    public string? CancellationReason { get; init; }
    public bool IsPublic { get; init; }
    public bool RequiresApproval { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
    public DateTimeOffset? CancelledAt { get; init; }
    public DateTimeOffset? CompletedAt { get; init; }
    public IReadOnlyCollection<ParticipantResponse> Participants { get; init; } = [];
}
