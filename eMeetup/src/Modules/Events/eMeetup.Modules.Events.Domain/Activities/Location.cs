using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;
using eMeetup.Common.Domain;

namespace eMeetup.Modules.Events.Domain.Activities;

public sealed class Location : ValueObject, IEquatable<Location>
{
    public required string Name { get; set; } = string.Empty;
    public string? Address { get; }
    public string? City { get; }
    public string? Country { get; }
    public double? Latitude { get; }
    public double? Longitude { get; }
    public string? Description { get; }
    public string? PlaceId { get; }        // Google Places ID / Yandex Maps ID
    public string? MeetingPoint { get; }   // "У входа в парк"

    private Location() { } // EF Core

    [JsonConstructor]
    [SetsRequiredMembers]
    private Location(
        string name,
        string? address,
        string? city,
        string? country,
        double? latitude,
        double? longitude,
        string? description,
        string? placeId,
        string? meetingPoint)
    {
        Name = name.Trim();
        Address = address?.Trim();
        City = city?.Trim();
        Country = country?.Trim();
        Latitude = latitude;
        Longitude = longitude;
        Description = description?.Trim();
        PlaceId = placeId;
        MeetingPoint = meetingPoint?.Trim();
    }

    // === FACTORY ===

    public static Result<Location> Create(
        string name,
        string? address = null,
        string? city = null,
        string? country = null,
        double? latitude = null,
        double? longitude = null,
        string? description = null,
        string? placeId = null,
        string? meetingPoint = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Location>(LocationErrors.NameRequired);

        if (name.Trim().Length > 200)
            return Result.Failure<Location>(LocationErrors.NameTooLong(200));

        if (address?.Length > 500)
            return Result.Failure<Location>(LocationErrors.AddressTooLong(500));

        if (city?.Length > 100)
            return Result.Failure<Location>(LocationErrors.CityTooLong(100));

        if (country?.Length > 100)
            return Result.Failure<Location>(LocationErrors.CountryTooLong(100));

        if (latitude.HasValue && (latitude < -90 || latitude > 90))
            return Result.Failure<Location>(LocationErrors.InvalidLatitude);

        if (longitude.HasValue && (longitude < -180 || longitude > 180))
            return Result.Failure<Location>(LocationErrors.InvalidLongitude);

        if (description?.Length > 1000)
            return Result.Failure<Location>(LocationErrors.DescriptionTooLong(1000));

        if (meetingPoint?.Length > 200)
            return Result.Failure<Location>(LocationErrors.MeetingPointTooLong(200));

        return Result.Success(new Location(
            name, address, city, country, latitude, longitude,
            description, placeId, meetingPoint));
    }

    // === DISTANCE ===

    public double? DistanceTo(double targetLat, double targetLng)
    {
        if (!Latitude.HasValue || !Longitude.HasValue)
            return null;

        return CalculateDistance(Latitude.Value, Longitude.Value, targetLat, targetLng);
    }

    public bool IsNear(double targetLat, double targetLng, double maxDistanceKm)
    {
        var distance = DistanceTo(targetLat, targetLng);
        return distance.HasValue && distance.Value <= maxDistanceKm;
    }

    public bool HasCoordinates => Latitude.HasValue && Longitude.HasValue;

    public string GetDisplayName()
    {
        if (!string.IsNullOrEmpty(City) && !string.IsNullOrEmpty(Country))
            return $"{Name}, {City}, {Country}";
        if (!string.IsNullOrEmpty(City))
            return $"{Name}, {City}";
        return Name;
    }

    // === EQUALITY ===

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Name;
        yield return Address ?? string.Empty;
        yield return City ?? string.Empty;
        yield return Country ?? string.Empty;
        yield return Latitude ?? 0d;
        yield return Longitude ?? 0d;
        yield return PlaceId ?? string.Empty;
    }

    // === PRIVATE ===

    private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371; // km
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180;

    public override string ToString() => GetDisplayName();

    public bool Equals(Location? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Name == other.Name
            && Address == other.Address
            && City == other.City
            && Country == other.Country
            && Latitude == other.Latitude
            && Longitude == other.Longitude
            && PlaceId == other.PlaceId;
    }

    public override bool Equals(object? obj) => Equals(obj as Location);

    public override int GetHashCode() =>
        HashCode.Combine(Name, Address, City, Country, Latitude, Longitude, PlaceId);
}
