using eMeetup.Common.Domain;
using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Abstractions.Authentication;
using eMeetup.Modules.Events.Application.Activities.Commands.CloseActivity;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace eMeetup.Modules.Events.Presentation.Activities;

internal sealed class CompleteActivityEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("activities/{id:guid}/complete", async (
            Guid id,
            IOrganizerContext organizerContext,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(new CompleteActivityCommand
            {
                ActivityId = id,
                OrganizerId = organizerContext.OrganizerId
            }, cancellationToken);

            return result.Match(
                () => Results.Ok(new { Message = "Activity closed successfully" }),
                error => ApiResults.Problem(error));
        })
        .RequireAuthorization(Permissions.ModifyActivities)
        .WithTags(Tags.Activities)
        .WithName("CompleteActivity");
    }
}
