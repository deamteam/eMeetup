using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Abstractions.Authentication;
using eMeetup.Modules.Events.Application.Templates.Commands.UpdateTemplate;
using eMeetup.Modules.Events.Domain.Activities;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace eMeetup.Modules.Events.Presentation.Templates;

internal sealed class UpdateTemplateEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("templates/{templateId:guid}", async (
            Guid templateId,
            Request request,
            IOrganizerContext organizerContext,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new UpdateTemplateCommand(
                TemplateId: templateId,
                Title: request.Title,
                Description: request.Description,
                CategoryId: request.CategoryId,
                Location: request.Location,
                MaxParticipants: request.MaxParticipants,
                MinParticipants: request.MinParticipants,
                Icon: request.Icon,
                Color: request.Color), ct);

            return result.Match(
                () => Results.Ok(new { Message = "Template updated successfully" }),
                error => ApiResults.Problem(error));
        })
        .RequireAuthorization()
        .WithTags(Tags.Templates)
        .WithName("UpdateTemplate");
    }

    internal sealed class Request
    {
        public string Title { get; init; } = string.Empty;
        public string? Description { get; init; }
        public int CategoryId { get; init; }
        public Location Location { get; init; } = null!;
        public int? MaxParticipants { get; init; }
        public int? MinParticipants { get; init; }
        public string? Icon { get; init; }
        public string? Color { get; init; }
    }
}
