using eMeetup.Common.Domain;
using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Abstractions.Authentication;
using eMeetup.Modules.Events.Application.Activities.Commands.JoinActivity;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;


namespace eMeetup.Modules.Events.Presentation.Activities;

internal sealed class JoinActivityEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("activities/{id:guid}/join", async (
            Guid id,
            IOrganizerContext organizerContext,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(new JoinActivityCommand
            {
                ActivityId = id,
                UserId = organizerContext.OrganizerId,
                UserDisplayName = organizerContext.OrganizerName,
                UserAvatarUrl = organizerContext.AvatarUrl
            }, cancellationToken);

            return result.Match(
                () => Results.Ok(new { Message = "Joined activity successfully" }),
                error => ApiResults.Problem(error));
        })
        .RequireAuthorization()
        .WithTags(Tags.Activities)
        .WithName("JoinActivity");
    }
}
