using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Abstractions.Authentication;
using eMeetup.Modules.Events.Application.Templates.Commands.CreateTemplate;
using eMeetup.Modules.Events.Domain.Activities;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace eMeetup.Modules.Events.Presentation.Templates;

internal sealed class CreateTemplateEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("templates", async (
            Request request,
            IOrganizerContext organizerContext,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new CreateTemplateCommand(
                OrganizerId: organizerContext.OrganizerId,
                Title: request.Title,
                Description: request.Description,
                CategoryId: request.CategoryId,
                Location: request.Location,
                MaxParticipants: request.MaxParticipants,
                MinParticipants: request.MinParticipants,
                Icon: request.Icon,
                Color: request.Color), ct);

            return result.Match(
                templateId => Results.Created(
                    $"/templates/{templateId}",
                    new { TemplateId = templateId, Message = "Template created successfully" }),
                error => ApiResults.Problem(error));
        })
        .RequireAuthorization()
        .WithTags(Tags.Templates)
        .WithName("CreateTemplate");
    }

    internal sealed class Request
    {
        public string Title { get; init; } = string.Empty;
        public string? Description { get; init; }
        public int CategoryId { get; init; }

        public Location Location { get; init; } = null!;   // ← как в Activity

        public int? MaxParticipants { get; init; }
        public int? MinParticipants { get; init; }
        public string? Icon { get; init; }
        public string? Color { get; init; }
    }
}
