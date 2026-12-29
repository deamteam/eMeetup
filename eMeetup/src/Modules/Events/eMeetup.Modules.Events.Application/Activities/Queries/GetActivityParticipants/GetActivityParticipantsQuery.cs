using eMeetup.Common.Application.Messaging;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;

namespace eMeetup.Modules.Events.Application.Activities.Queries.GetActivityParticipants;

public sealed record GetActivityParticipantsQuery : IQuery<IReadOnlyCollection<ParticipantResponse>>
{
    public Guid ActivityId { get; init; }
    public string? RsvpStatus { get; init; }
    public string? Role { get; init; }
}
