using eMeetup.Common.Application.Messaging;
using eMeetup.Modules.Events.Domain.Templates;

namespace eMeetup.Modules.Events.Application.Templates.Queries.GetMyTemplates;

public sealed record GetMyTemplatesQuery(
    Guid OrganizerId,
    int Page = 1,
    int PageSize = 20) : IQuery<List<ActivityTemplate>>;
