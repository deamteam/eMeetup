namespace eMeetup.Modules.Events.Application.Activities.Queries.Common;

public sealed record SearchActivitiesResponse
{
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public IReadOnlyCollection<ActivityListItemResponse> Activities { get; init; }
        = Array.Empty<ActivityListItemResponse>();
}
