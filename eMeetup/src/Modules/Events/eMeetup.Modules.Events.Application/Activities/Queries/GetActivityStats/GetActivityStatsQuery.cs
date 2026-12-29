using eMeetup.Common.Application.Messaging;

namespace eMeetup.Modules.Events.Application.Activities.Queries.GetActivityStats;

public sealed record GetActivityStatsQuery : IQuery<ActivityStatsResponse>
{
    public Guid ActivityId { get; init; }
}
