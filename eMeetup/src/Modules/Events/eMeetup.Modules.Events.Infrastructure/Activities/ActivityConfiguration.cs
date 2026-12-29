using System;
using System.Collections.Generic;
using eMeetup.Modules.Events.Infrastructure;
using eMeetup.Modules.Events.Domain.Activities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eMeetup.Modules.Events.Infrastructure.Activities;

internal sealed class ActivityConfiguration : IEntityTypeConfiguration<Activity>
{
    public void Configure(EntityTypeBuilder<Activity> builder)
    {
        builder.ToTable("activities", "events");

        // === PRIMARY KEY ===
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id)
            .IsRequired()
            .HasDefaultValueSql("gen_random_uuid()");

        // === ORGANIZER SNAPSHOT ===
        builder.Property(a => a.OrganizerId)
            .IsRequired()
            .HasColumnName("organizer_id");

        builder.Property(a => a.OrganizerName)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("organizer_name");

        builder.Property(a => a.OrganizerAvatarUrl)
            .HasMaxLength(500)
            .HasColumnName("organizer_avatar_url");

        // === TEMPLATE REFERENCE ===
        builder.Property(a => a.TemplateId)
            .HasColumnName("template_id");

        builder.HasOne(a => a.Template)
            .WithMany()
            .HasForeignKey(a => a.TemplateId)
            .OnDelete(DeleteBehavior.SetNull);

        // === CONTENT ===
        builder.Property(a => a.Title)
            .IsRequired()
            .HasMaxLength(200)
            .HasColumnName("title");

        builder.Property(a => a.Description)
            .HasMaxLength(5000)
            .HasColumnName("description");

        builder.Property(a => a.Icon)
            .HasMaxLength(50)
            .HasColumnName("icon");

        builder.Property(a => a.Color)
            .HasMaxLength(7)
            .HasColumnName("color");

        // === CATEGORY ===
        builder.Property(a => a.CategoryId)
            .IsRequired()
            .HasColumnName("category_id");

        builder.HasOne(a => a.Category)
            .WithMany()
            .HasForeignKey(a => a.CategoryId)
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

        // === SCHEDULE ===
        builder.Property(a => a.StartTime)
            .IsRequired()
            .HasColumnName("start_time");

        builder.Property(a => a.EndTime)
            .IsRequired()
            .HasColumnName("end_time");

        // === CAPACITY ===
        builder.Property(a => a.MaxParticipants)
            .HasColumnName("max_participants");

        builder.Property(a => a.MinParticipants)
            .HasColumnName("min_participants");

        builder.Property(a => a.CurrentParticipantsCount)
            .IsRequired()
            .HasDefaultValue(0)
            .HasColumnName("current_participants_count");

        // === STATUS ===
        builder.Property(a => a.Status)
            .IsRequired()
            .HasConversion<int>()
            .HasSentinel(ActivityStatus.Scheduled)
            .HasDefaultValue(ActivityStatus.Scheduled)
            .HasColumnName("status");

        builder.Property(a => a.CancellationReason)
            .HasMaxLength(1000)
            .HasColumnName("cancellation_reason");

        // === VISIBILITY ===
        builder.Property(a => a.IsPublic)
            .IsRequired()
            .HasDefaultValue(true)
            .HasColumnName("is_public");

        builder.Property(a => a.RequiresApproval)
            .IsRequired()
            .HasDefaultValue(false)
            .HasColumnName("requires_approval");

        // === META ===
        builder.Property(a => a.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnName("created_at");

        builder.Property(a => a.UpdatedAt)
            .HasColumnName("updated_at");

        builder.Property(a => a.CancelledAt)
            .HasColumnName("cancelled_at");

        builder.Property(a => a.CompletedAt)
            .HasColumnName("completed_at");

        // === RELATIONSHIPS ===
        builder.HasMany(a => a.Participants)
            .WithOne()
            .HasForeignKey(p => p.ActivityId)
            .OnDelete(DeleteBehavior.Cascade);

        // === INDEXES ===
        builder.HasIndex(a => a.OrganizerId)
            .HasDatabaseName("ix_activities_organizer_id");

        builder.HasIndex(a => a.CategoryId)
            .HasDatabaseName("ix_activities_category_id");

        builder.HasIndex(a => a.TemplateId)
            .HasDatabaseName("ix_activities_template_id");

        builder.HasIndex(a => a.Status)
            .HasDatabaseName("ix_activities_status");

        builder.HasIndex(a => a.StartTime)
            .HasDatabaseName("ix_activities_start_time");

        builder.HasIndex(a => a.EndTime)
            .HasDatabaseName("ix_activities_end_time");

        builder.HasIndex(a => a.IsPublic)
            .HasDatabaseName("ix_activities_is_public");

        builder.HasIndex(a => new { a.Status, a.StartTime })
            .HasDatabaseName("ix_activities_status_start_time");

        builder.HasIndex(a => new { a.OrganizerId, a.Status })
            .HasDatabaseName("ix_activities_organizer_status");

        builder.HasIndex(a => new { a.IsPublic, a.Status, a.StartTime })
            .HasDatabaseName("ix_activities_public_status_start");
    }
}
