using eMeetup.Common.Application.Messaging;

namespace eMeetup.Modules.Events.Application.Activities.Commands.CloseActivity;

public sealed record CompleteActivityCommand : ICommand
{
    public Guid ActivityId { get; init; }
    public Guid OrganizerId { get; init; }
}
