using eMeetup.Common.Application.Messaging;


namespace eMeetup.Modules.Events.Application.Activities.Commands.JoinActivity;

public sealed record JoinActivityCommand : ICommand
{
    public Guid ActivityId { get; init; }
    public Guid UserId { get; init; }
    public string UserDisplayName { get; init; } = string.Empty;
    public string? UserAvatarUrl { get; init; }
}
