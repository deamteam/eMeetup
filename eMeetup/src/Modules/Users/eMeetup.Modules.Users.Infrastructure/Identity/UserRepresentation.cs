namespace eMeetup.Modules.Users.Infrastructure.Identity;

// POST body
internal sealed record UserRepresentation(
    string Username,
    string Email,
    bool EmailVerified,
    bool Enabled,
    CredentialRepresentation[] Credentials);

// GET/PUT body — только поля Keycloak, без bio/locality/street/interests/uri
internal sealed record UserProfileRepresentation
{
    public string? Id { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public bool EmailVerified { get; set; }
    public bool Enabled { get; set; } = true;
    public Dictionary<string, List<string>>? Attributes { get; set; }
}
