using eMeetup.Common.Application.EventBus;

namespace eMeetup.Modules.Users.IntegrationEvents;

public sealed class UserProfileUpdatedIntegrationEvent : IntegrationEvent
{
    public UserProfileUpdatedIntegrationEvent(
    Guid id,
    DateTime occurredOnUtc,
    Guid userId,
    string? avatarUrl)
    : base(id, occurredOnUtc)
    {
        UserId = userId;
        AvatarUrl = avatarUrl;
    }

    public Guid UserId { get; init; }
    public string? AvatarUrl { get; init; }
}

