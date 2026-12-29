namespace eMeetup.Modules.Users.Infrastructure.Identity;

internal sealed class KeyCloakOptions
{
    public required string AdminUrl { get; set; }

    public required string TokenUrl { get; set; }

    public required string ConfidentialClientId { get; set; }

    public required string ConfidentialClientSecret { get; set; }

    public required string PublicClientId { get; set; }
}
