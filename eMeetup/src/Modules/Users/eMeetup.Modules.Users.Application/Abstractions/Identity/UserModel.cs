using eMeetup.Modules.Users.Domain.Users;
using Microsoft.AspNetCore.Http;

namespace eMeetup.Modules.Users.Application.Abstractions.Identity;

// Для регистрации — только identity-поля
public sealed record UserModel(
    string Email,
    string Password,
    string Username);

// То, что читаем из Keycloak — только identity
public sealed record UserIdentityModel(
    Guid IdentityId,
    string Email,
    string UserName,
    bool EmailVerified,
    bool Enabled);


