using eMeetup.Common.Domain;
using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;
using eMeetup.Modules.Events.Application.Activities.Queries.GetActivityById;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace eMeetup.Modules.Events.Presentation.Activities;

internal sealed class GetActivityByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("activities/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<ActivityResponse> result = await sender.Send(
                new GetActivityByIdQuery { ActivityId = id }, cancellationToken);

            return result.Match(
                activity => Results.Ok(activity),
                error => ApiResults.Problem(error));
        })
        .AllowAnonymous()
        .WithTags(Tags.Activities)
        .WithName("GetActivityById");
    }
}
