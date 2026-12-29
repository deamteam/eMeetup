using eMeetup.Common.Application.Messaging;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;

namespace eMeetup.Modules.Events.Application.Activities.Queries.GetUpcomingActivities;

public sealed record GetUpcomingActivitiesQuery : IQuery<IReadOnlyCollection<ActivityListItemResponse>>
{
    public int Limit { get; init; } = 20;
    public int? CategoryId { get; init; }
    public string? City { get; init; }
}
