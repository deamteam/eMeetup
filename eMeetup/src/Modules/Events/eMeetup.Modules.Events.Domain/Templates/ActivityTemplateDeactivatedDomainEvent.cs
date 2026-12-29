using eMeetup.Common.Domain;

namespace eMeetup.Modules.Events.Domain.Templates;

public sealed class ActivityTemplateDeactivatedDomainEvent(Guid templateId, Guid organizerId) : DomainEvent
{
    public Guid TemplateId { get; init; } = templateId;
    public Guid OrganizerId { get; init; } = organizerId;
}
