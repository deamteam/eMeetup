using eMeetup.Common.Application.Messaging;
using eMeetup.Modules.Events.Domain.Activities;

namespace eMeetup.Modules.Events.Application.Templates.Commands.UpdateTemplate;

public sealed record UpdateTemplateCommand(
    Guid TemplateId,
    string Title,
    string? Description,
    int CategoryId,
    Location Location,
    int? MaxParticipants = null,
    int? MinParticipants = null,
    string? Icon = null,
    string? Color = null) : ICommand;
