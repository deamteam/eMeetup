using eMeetup.Common.Application.Messaging;
using eMeetup.Modules.Events.Domain.Templates;

namespace eMeetup.Modules.Events.Application.Templates.Queries.GetTemplate;

public sealed record GetTemplateQuery(Guid TemplateId) : IQuery<ActivityTemplate>;
