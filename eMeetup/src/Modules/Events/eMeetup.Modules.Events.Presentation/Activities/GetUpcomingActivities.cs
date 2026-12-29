using eMeetup.Common.Domain;
using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;
using eMeetup.Modules.Events.Application.Activities.Queries.GetUpcomingActivities;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace eMeetup.Modules.Events.Presentation.Activities;

internal sealed class GetUpcomingActivitiesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("activities/upcoming", async (
            int? limit,
            int? categoryId,
            string? city,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyCollection<ActivityListItemResponse>> result = await sender.Send(
                new GetUpcomingActivitiesQuery
                {
                    Limit = limit ?? 20,
                    CategoryId = categoryId,
                    City = city
                }, cancellationToken);

            return result.Match(
                activities => Results.Ok(activities),
                error => ApiResults.Problem(error));
        })
        .AllowAnonymous()
        .WithTags(Tags.Activities)
        .WithName("GetUpcomingActivities");
    }
}
