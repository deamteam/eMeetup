using eMeetup.Common.Presentation.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Routing;
using eMeetup.Common.Domain;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using eMeetup.Modules.Events.Application.Activities.Queries.GetActivityParticipants;

namespace eMeetup.Modules.Events.Presentation.Activities;

internal sealed class GetActivityParticipantsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("activities/{id:guid}/participants", async (
            Guid id,
            string? rsvpStatus,
            string? role,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyCollection<ParticipantResponse>> result = await sender.Send(
                new GetActivityParticipantsQuery
                {
                    ActivityId = id,
                    RsvpStatus = rsvpStatus,
                    Role = role
                }, cancellationToken);

            return result.Match(
                participants => Results.Ok(participants),
                error => ApiResults.Problem(error));
        })
        .AllowAnonymous()
        .WithTags(Tags.Activities)
        .WithName("GetActivityParticipants");
    }
}
