using eMeetup.Modules.Events.Application.Activities.Queries.SearchActivities;

namespace eMeetup.Modules.Events.Application.Activities.Queries.Common;

public sealed record ParticipantResponse
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string UserDisplayName { get; init; } = string.Empty;
    public string? UserAvatarUrl { get; init; }
    public int RsvpStatus { get; init; }
    public int Role { get; init; }
    public int AttendanceStatus { get; init; }
    public int? PlusOneCount { get; init; }
    public string? Message { get; init; }
    public DateTimeOffset JoinedAt { get; init; }
    public DateTimeOffset? RespondedAt { get; init; }
    public DateTimeOffset? CheckedInAt { get; init; }
}
