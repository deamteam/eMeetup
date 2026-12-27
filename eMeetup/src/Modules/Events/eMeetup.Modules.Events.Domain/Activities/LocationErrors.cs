using eMeetup.Common.Domain;

namespace eMeetup.Modules.Events.Domain.Activities;

public static class LocationErrors
{
    public static Error NameRequired =>
        Error.Validation("Location.NameRequired", "Location name is required");

    public static Error NameTooLong(int maxLength) =>
        Error.Validation("Location.NameTooLong", $"Location name cannot exceed {maxLength} characters");

    public static Error AddressTooLong(int maxLength) =>
        Error.Validation("Location.AddressTooLong", $"Address cannot exceed {maxLength} characters");

    public static Error CityTooLong(int maxLength) =>
        Error.Validation("Location.CityTooLong", $"City cannot exceed {maxLength} characters");

    public static Error CountryTooLong(int maxLength) =>
        Error.Validation("Location.CountryTooLong", $"Country cannot exceed {maxLength} characters");

    public static Error InvalidLatitude =>
        Error.Validation("Location.InvalidLatitude", "Latitude must be between -90 and 90");

    public static Error InvalidLongitude =>
        Error.Validation("Location.InvalidLongitude", "Longitude must be between -180 and 180");

    public static Error DescriptionTooLong(int maxLength) =>
        Error.Validation("Location.DescriptionTooLong", $"Description cannot exceed {maxLength} characters");

    public static Error MeetingPointTooLong(int maxLength) =>
        Error.Validation("Location.MeetingPointTooLong", $"Meeting point cannot exceed {maxLength} characters");

    public static Error NotFound(Guid locationId) =>
        Error.NotFound("Location.NotFound", $"Location with ID '{locationId}' was not found");

    public static Error InvalidCoordinates =>
        Error.Validation("Location.InvalidCoordinates", "Coordinates are required for distance calculation");
}
