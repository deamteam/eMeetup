using eMeetup.Common.Application.Messaging;
using eMeetup.Modules.Users.Domain.Users;

namespace eMeetup.Modules.Users.Application.Users.SetPersonalInfo;

public sealed record SetPersonalInfoCommand(
    Guid IdentityId,
    DateTime DateOfBirth,
    Gender Gender) : ICommand;
