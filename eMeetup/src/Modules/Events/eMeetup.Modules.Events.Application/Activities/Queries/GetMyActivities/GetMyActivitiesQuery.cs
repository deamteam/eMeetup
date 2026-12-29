using eMeetup.Common.Application.Messaging;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;
using eMeetup.Modules.Events.Application.Activities.Queries.SearchActivities;

namespace eMeetup.Modules.Events.Application.Activities.Queries.GetMyActivities;

public sealed record GetMyActivitiesQuery(
    Guid OrganizerId,
    string? Status,
    bool? OnlyUpcoming,
    int Page,
    int PageSize) : IQuery<SearchActivitiesResponse>;
