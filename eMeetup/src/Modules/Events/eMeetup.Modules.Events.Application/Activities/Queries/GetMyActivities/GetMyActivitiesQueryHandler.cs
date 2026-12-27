using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;
using eMeetup.Modules.Events.Application.Activities.Queries.SearchActivities;
using MediatR;

namespace eMeetup.Modules.Events.Application.Activities.Queries.GetMyActivities;

internal sealed class GetMyActivitiesQueryHandler(ISender sender)
    : IQueryHandler<GetMyActivitiesQuery, SearchActivitiesResponse>
{
    public async Task<Result<SearchActivitiesResponse>> Handle(
        GetMyActivitiesQuery request,
        CancellationToken cancellationToken)
    {
        // Переиспользуем SearchActivitiesQuery с фильтром по OrganizerId
        var result = await sender.Send(new SearchActivitiesQuery(
            OrganizerId: request.OrganizerId,
            CategoryId: null,
            Status: request.Status,
            IsPublic: null,
            StartDate: null,
            EndDate: null,
            City: null,
            OnlyUpcoming: request.OnlyUpcoming,
            SortBy: "startTime",
            Page: request.Page,
            PageSize: request.PageSize), cancellationToken);

        return result;
    }
}
