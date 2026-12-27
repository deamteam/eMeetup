using eMeetup.Modules.Events.Domain.Activities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eMeetup.Modules.Events.Infrastructure.Activities;

internal sealed class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        // Это Owned Entity, мапится в JSON-колонку "location"
        // Владелец (Activity / ActivityTemplate) вызывает ToJson("location")
        // Здесь — только свойства

        builder.Property(l => l.Name)
            .HasMaxLength(200)
            .HasJsonPropertyName("name");

        builder.Property(l => l.Address)
            .HasMaxLength(500)
            .HasJsonPropertyName("address");

        builder.Property(l => l.City)
            .HasMaxLength(100)
            .HasJsonPropertyName("city");

        builder.Property(l => l.Country)
            .HasMaxLength(100)
            .HasJsonPropertyName("country");

        builder.Property(l => l.Latitude)
            .HasPrecision(10, 8)
            .HasJsonPropertyName("lat");

        builder.Property(l => l.Longitude)
            .HasPrecision(11, 8)
            .HasJsonPropertyName("lng");

        builder.Property(l => l.Description)
            .HasMaxLength(1000)
            .HasJsonPropertyName("description");

        builder.Property(l => l.PlaceId)
            .HasMaxLength(200)
            .HasJsonPropertyName("place_id");

        builder.Property(l => l.MeetingPoint)
            .HasMaxLength(200)
            .HasJsonPropertyName("meeting_point");
    }
}
