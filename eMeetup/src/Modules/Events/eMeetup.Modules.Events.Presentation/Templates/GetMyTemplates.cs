using eMeetup.Common.Domain;
using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Abstractions.Authentication;
using eMeetup.Modules.Events.Application.Templates.Queries.GetMyTemplates;
using eMeetup.Modules.Events.Domain.Templates;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace eMeetup.Modules.Events.Presentation.Templates;

internal sealed class GetMyTemplates : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("templates/my", async (
            IOrganizerContext organizerContext,
            ISender sender,
            CancellationToken ct) =>
        {
            Result<List<ActivityTemplate>> result = await sender.Send(
                new GetMyTemplatesQuery(organizerContext.OrganizerId), ct);

            return result.Match(
                templates => Results.Ok(templates),
                error => ApiResults.Problem(error));
        })
        .RequireAuthorization()
        .WithTags(Tags.Templates)
        .WithName("GetMyTemplates");
    }
}
