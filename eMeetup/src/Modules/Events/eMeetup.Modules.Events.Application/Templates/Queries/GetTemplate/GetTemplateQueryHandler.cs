using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Domain.Templates;

namespace eMeetup.Modules.Events.Application.Templates.Queries.GetTemplate;

internal sealed class GetTemplateQueryHandler(
    IActivityTemplateRepository templateRepository)
    : IQueryHandler<GetTemplateQuery, ActivityTemplate>
{
    public async Task<Result<ActivityTemplate>> Handle(
        GetTemplateQuery request,
        CancellationToken cancellationToken)
    {
        var template = await templateRepository.GetByIdAsync(
            request.TemplateId, cancellationToken);

        if (template is null)
            return Result.Failure<ActivityTemplate>(
                ActivityTemplateErrors.NotFound(request.TemplateId));

        return Result.Success(template);
    }
}
