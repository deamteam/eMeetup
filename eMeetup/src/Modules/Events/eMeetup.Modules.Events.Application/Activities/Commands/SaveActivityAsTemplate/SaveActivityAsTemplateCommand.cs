using eMeetup.Common.Domain;
using MediatR;

namespace eMeetup.Modules.Events.Application.Activities.Commands.SaveActivityAsTemplate;

public sealed record SaveActivityAsTemplateCommand(
    Guid ActivityId,
    Guid OrganizerId) : IRequest<Result<Guid>>;
