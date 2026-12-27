using eMeetup.Common.Domain;
using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Abstractions.Authentication;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;
using eMeetup.Modules.Events.Application.Activities.Queries.GetMyActivities;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace eMeetup.Modules.Events.Presentation.Activities;

internal sealed class GetMyActivitiesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("activities/my", async (
            string? status,
            bool? onlyUpcoming,
            int? page,
            int? pageSize,
            IOrganizerContext organizerContext,
            ISender sender,
            CancellationToken ct) =>
        {
            Result<SearchActivitiesResponse> result = await sender.Send(
                new GetMyActivitiesQuery(
                    OrganizerId: organizerContext.OrganizerId,
                    Status: status,
                    OnlyUpcoming: onlyUpcoming,
                    Page: page ?? 1,
                    PageSize: pageSize ?? 20), ct);

            return result.Match(
                response => Results.Ok(response),
                error => ApiResults.Problem(error));
        })
        .RequireAuthorization(Permissions.GetActivities)
        .WithTags("Activities")
        .WithName("GetMyActivities");
    }
}
