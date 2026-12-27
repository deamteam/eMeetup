using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Domain.Templates;

namespace eMeetup.Modules.Events.Application.Templates.Queries.GetMyTemplates;

internal sealed class GetMyTemplatesQueryHandler(
    IActivityTemplateRepository templateRepository)
    : IQueryHandler<GetMyTemplatesQuery, List<ActivityTemplate>>
{
    public async Task<Result<List<ActivityTemplate>>> Handle(
        GetMyTemplatesQuery request,
        CancellationToken cancellationToken)
    {
        var templates = await templateRepository.GetByOrganizerAsync(
            request.OrganizerId,
            cancellationToken);

        return Result.Success(templates);
    }
}
