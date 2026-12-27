using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Abstractions.Authentication;
using eMeetup.Modules.Events.Application.Activities.Commands.CreateActivity;
using eMeetup.Modules.Events.Domain.Activities;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;



namespace eMeetup.Modules.Events.Presentation.Activities;

internal sealed class CreateActivityEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("activities", async (
            Request request,
            IOrganizerContext organizerContext,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new CreateActivityCommand(
                OrganizerId: organizerContext.OrganizerId,
                OrganizerName: organizerContext.OrganizerName,
                OrganizerAvatarUrl: organizerContext.AvatarUrl,
                CategoryId: request.CategoryId,
                Title: request.Title,
                Description: request.Description,
                Location: request.Location,
                StartTime: request.StartTime,
                EndTime: request.EndTime,
                MaxParticipants: request.MaxParticipants,
                MinParticipants: request.MinParticipants,
                IsPublic: request.IsPublic,
                RequiresApproval: request.RequiresApproval,
                Icon: request.Icon,
                Color: request.Color), ct);

            return result.Match(
                activityId => Results.Created($"/activities/{activityId}", new { ActivityId = activityId }),
                error => ApiResults.Problem(error));
        })
        .RequireAuthorization()
        .WithTags(Tags.Activities)
        .WithName("CreateActivity");
    }

    internal sealed class Request
    {
        public int CategoryId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public Location Location { get; init; } = null!;
        public DateTimeOffset StartTime { get; init; }
        public DateTimeOffset EndTime { get; init; }
        public int? MaxParticipants { get; init; }
        public int? MinParticipants { get; init; }
        public bool IsPublic { get; init; } = true;
        public bool RequiresApproval { get; init; }
        public string? Icon { get; init; }
        public string? Color { get; init; }
    }
}
