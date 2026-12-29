using eMeetup.Common.Domain;
using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Abstractions.Authentication;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;
using eMeetup.Modules.Events.Application.Activities.Queries.GetJoinedActivities;
using eMeetup.Modules.Events.Presentation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Events.Presentation.Activities;

internal sealed class GetJoinedActivitiesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("activities/my/joined", async (
            string? rsvpStatus,
            bool? onlyUpcoming,
            int? page,
            int? pageSize,
            IOrganizerContext organizerContext,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<SearchActivitiesResponse> result = await sender.Send(new GetJoinedActivitiesQuery
            {
                UserId = organizerContext.OrganizerId,
                RsvpStatus = rsvpStatus,
                OnlyUpcoming = onlyUpcoming,
                Page = page ?? 1,
                PageSize = pageSize ?? 20
            }, cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                error => ApiResults.Problem(error));
        })
        .RequireAuthorization(Permissions.GetActivities)
        .WithTags(Tags.Activities)
        .WithName("GetJoinedActivities");
    }
}
