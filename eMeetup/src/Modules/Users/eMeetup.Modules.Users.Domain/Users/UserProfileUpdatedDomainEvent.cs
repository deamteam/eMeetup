using eMeetup.Common.Domain;

namespace eMeetup.Modules.Users.Domain.Users;

public class UserProfileUpdatedDomainEvent(Guid userId, string? avatarUrl) : DomainEvent
{
    public Guid UserId { get; init; } = userId;
    public string? AvatarUri { get; } = avatarUrl;
}
