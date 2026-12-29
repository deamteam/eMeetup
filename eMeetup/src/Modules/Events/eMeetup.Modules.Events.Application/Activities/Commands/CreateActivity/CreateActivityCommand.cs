using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Domain.Activities;
using MediatR;

namespace eMeetup.Modules.Events.Application.Activities.Commands.CreateActivity;

public sealed record CreateActivityCommand(
    Guid OrganizerId,
    string OrganizerName,
    string? OrganizerAvatarUrl,
    int CategoryId,
    string Title,
    string Description,
    Location Location,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    int? MaxParticipants = null,
    int? MinParticipants = null,
    bool IsPublic = true,
    bool RequiresApproval = false,
    string? Icon = null,
    string? Color = null) : IRequest<Result<Guid>>;
