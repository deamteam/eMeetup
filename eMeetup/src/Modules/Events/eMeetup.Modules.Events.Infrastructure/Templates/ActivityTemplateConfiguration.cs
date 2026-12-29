using eMeetup.Modules.Events.Domain.Templates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eMeetup.Modules.Events.Infrastructure.Templates;

internal sealed class ActivityTemplateConfiguration : IEntityTypeConfiguration<ActivityTemplate>
{
    public void Configure(EntityTypeBuilder<ActivityTemplate> builder)
    {
        builder.ToTable("activity_templates", "events");

        // === PRIMARY KEY ===
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).IsRequired().HasDefaultValueSql("gen_random_uuid()");

        // === ORGANIZER SNAPSHOT ===
        builder.Property(t => t.OrganizerId).IsRequired().HasColumnName("organizer_id");

        // === CONTENT ===
        builder.Property(t => t.Title).IsRequired().HasMaxLength(200).HasColumnName("title");
        builder.Property(t => t.Description).HasMaxLength(5000).HasColumnName("description");
        builder.Property(t => t.Icon).HasMaxLength(50).HasColumnName("icon");
        builder.Property(t => t.Color).HasMaxLength(7).HasColumnName("color");

        // === CATEGORY ===
        builder.Property(t => t.CategoryId).IsRequired().HasColumnName("category_id");
        builder.HasOne(t => t.Category)
            .WithMany()
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // === LOCATION (JSON) ===
        builder.OwnsOne(a => a.Location, loc =>
        {
            loc.ToJson("location");

            loc.Property(l => l.Name).HasMaxLength(200).HasJsonPropertyName("name");
            loc.Property(l => l.Address).HasMaxLength(500).HasJsonPropertyName("address");
            loc.Property(l => l.City).HasMaxLength(100).HasJsonPropertyName("city");
            loc.Property(l => l.Country).HasMaxLength(100).HasJsonPropertyName("country");
            loc.Property(l => l.Latitude).HasPrecision(10, 8).HasJsonPropertyName("lat");
            loc.Property(l => l.Longitude).HasPrecision(11, 8).HasJsonPropertyName("lng");
            loc.Property(l => l.Description).HasMaxLength(1000).HasJsonPropertyName("description");
            loc.Property(l => l.PlaceId).HasMaxLength(200).HasJsonPropertyName("place_id");
            loc.Property(l => l.MeetingPoint).HasMaxLength(200).HasJsonPropertyName("meeting_point");
        });

        // === CAPACITY ===
        builder.Property(t => t.MaxParticipants).HasColumnName("max_participants");
        builder.Property(t => t.MinParticipants).HasColumnName("min_participants");

        // === META ===
        builder.Property(t => t.IsActive).IsRequired().HasDefaultValue(true).HasColumnName("is_active");
        builder.Property(t => t.UsageCount).IsRequired().HasDefaultValue(0).HasColumnName("usage_count");
        builder.Property(t => t.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_at");
        builder.Property(t => t.UpdatedAt).HasColumnName("updated_at");
        builder.Property(t => t.SourceActivityId).HasColumnName("source_activity_id");

        // === INDEXES ===
        builder.HasIndex(t => t.OrganizerId).HasDatabaseName("ix_activity_templates_organizer_id");
        builder.HasIndex(t => t.CategoryId).HasDatabaseName("ix_activity_templates_category_id");
        builder.HasIndex(t => t.IsActive).HasDatabaseName("ix_activity_templates_is_active");
        builder.HasIndex(t => new { t.OrganizerId, t.IsActive })
            .HasDatabaseName("ix_activity_templates_organizer_active");
    }
}
