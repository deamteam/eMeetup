using eMeetup.Common.Domain;
using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Templates.Queries.GetTemplate;
using eMeetup.Modules.Events.Domain.Templates;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace eMeetup.Modules.Events.Presentation.Templates;

internal sealed class GetTemplate : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("templates/{templateId:guid}", async (
            Guid templateId,
            ISender sender,
            CancellationToken ct) =>
        {
            Result<ActivityTemplate> result = await sender.Send(
                new GetTemplateQuery(templateId), ct);

            return result.Match(
                template => Results.Ok(template),
                error => ApiResults.Problem(error));
        })
        .RequireAuthorization()
        .WithTags(Tags.Templates)
        .WithName("GetTemplate");
    }
}
