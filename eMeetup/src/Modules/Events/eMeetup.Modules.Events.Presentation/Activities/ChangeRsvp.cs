using eMeetup.Common.Domain;
using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Abstractions.Authentication;
using eMeetup.Modules.Events.Application.Activities.Commands.ChangeRsvp;
using eMeetup.Modules.Events.Domain.Activities;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace eMeetup.Modules.Events.Presentation.Activities;

internal sealed class ChangeRsvpEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("activities/{id:guid}/rsvp", async (
            Guid id,
            Request request,
            IOrganizerContext organizerContext,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(new ChangeRsvpCommand
            {
                ActivityId = id,
                UserId = organizerContext.OrganizerId,
                RsvpStatus = request.RsvpStatus,
                Message = request.Message
            }, cancellationToken);

            return result.Match(
                () => Results.Ok(new { Message = "RSVP updated successfully" }),
                error => ApiResults.Problem(error));
        })
        .RequireAuthorization(Permissions.ModifyActivities)
        .WithTags(Tags.Activities)
        .WithName("ChangeRsvp");
    }

    internal sealed class Request
    {
        public RsvpStatus RsvpStatus { get; init; }
        public string? Message { get; init; }
    }
}
