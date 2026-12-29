using eMeetup.Common.Presentation.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Routing;
using eMeetup.Common.Domain;
using eMeetup.Common.Presentation.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using eMeetup.Modules.Events.Application.Activities.Queries.GetActivityStats;

namespace eMeetup.Modules.Events.Presentation.Activities;

internal sealed class GetActivityStatsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("activities/{id:guid}/stats", async (
            Guid id,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<ActivityStatsResponse> result = await sender.Send(
                new GetActivityStatsQuery { ActivityId = id }, cancellationToken);

            return result.Match(
                stats => Results.Ok(stats),
                error => ApiResults.Problem(error));
        })
        .RequireAuthorization()
        .WithTags(Tags.Activities)
        .WithName("GetActivityStats");
    }
}
