using System;
using System.Collections.Generic;
using System.Text;
using eMeetup.Modules.Events.Domain.Activities;
using eMeetup.Modules.Events.Domain.ActivityParticipants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eMeetup.Modules.Events.Infrastructure.ActivityParticipants;

internal sealed class ActivityParticipantConfiguration : IEntityTypeConfiguration<ActivityParticipant>
{
    public void Configure(EntityTypeBuilder<ActivityParticipant> builder)
    {
        builder.ToTable("activity_participants", "events");

        // === PRIMARY KEY ===
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .ValueGeneratedNever()
            .IsRequired()
            .HasDefaultValueSql("gen_random_uuid()");

        // === RELATIONSHIP ===
        builder.Property(p => p.ActivityId)
            .IsRequired()
            .HasColumnName("activity_id");

        builder.HasOne(p => p.Activity)
            .WithMany(a => a.Participants)
            .HasForeignKey(p => p.ActivityId)
            .OnDelete(DeleteBehavior.Cascade);

        // === USER SNAPSHOT ===
        builder.Property(p => p.UserId)
            .IsRequired()
            .HasColumnName("user_id");

        builder.Property(p => p.UserDisplayName)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("user_display_name");

        builder.Property(p => p.UserAvatarUrl)
            .HasMaxLength(500)
            .HasColumnName("user_avatar_url");

        // === RSVP ===
        builder.Property(p => p.RsvpStatus)
            .IsRequired()
            .HasConversion<int>()
            .HasSentinel(RsvpStatus.Pending)
            .HasDefaultValue(RsvpStatus.Pending)
            .HasColumnName("rsvp_status");

        builder.Property(p => p.Role)
            .IsRequired()
            .HasConversion<int>()
            .HasSentinel(ParticipantRole.Participant)
            .HasDefaultValue(ParticipantRole.Participant)
            .HasColumnName("role");

        builder.Property(p => p.Message)
            .HasMaxLength(500)
            .HasColumnName("message");

        builder.Property(p => p.PlusOneCount)
            .HasColumnName("plus_one_count");

        // === ATTENDANCE ===
        builder.Property(p => p.AttendanceStatus)
            .IsRequired()
            .HasConversion<int>()
            .HasSentinel(AttendanceStatus.Unknown)
            .HasDefaultValue(AttendanceStatus.Unknown)
            .HasColumnName("attendance_status");

        builder.Property(p => p.CheckedInAt)
            .HasColumnName("checked_in_at");

        builder.Property(p => p.AttendanceNote)
            .HasMaxLength(500)
            .HasColumnName("attendance_note");

        // === TIMESTAMPS ===
        builder.Property(p => p.JoinedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnName("joined_at");

        builder.Property(p => p.RespondedAt)
            .HasColumnName("responded_at");

        builder.Property(p => p.CancelledAt)
            .HasColumnName("cancelled_at");

        builder.Property(p => p.UpdatedAt)
            .HasColumnName("updated_at");

        // === IGNORE (computed properties) ===
        builder.Ignore(p => p.IsOrganizer);
        builder.Ignore(p => p.IsCoOrganizer);
        builder.Ignore(p => p.IsParticipant);
        builder.Ignore(p => p.HasAccepted);
        builder.Ignore(p => p.HasDeclined);
        builder.Ignore(p => p.HasCancelled);
        builder.Ignore(p => p.IsPending);
        builder.Ignore(p => p.IsWaitlisted);
        builder.Ignore(p => p.HasAttended);
        builder.Ignore(p => p.IsNoShow);

        // === INDEXES ===

        // Уникальность: пользователь может быть в активности только один раз
        builder.HasIndex(p => new { p.ActivityId, p.UserId })
            .IsUnique()
            .HasDatabaseName("ix_activity_participants_activity_user");

        // По активности (для списка участников)
        builder.HasIndex(p => p.ActivityId)
            .HasDatabaseName("ix_activity_participants_activity_id");

        // По пользователю (для "мои активности")
        builder.HasIndex(p => p.UserId)
            .HasDatabaseName("ix_activity_participants_user_id");

        // По статусам
        builder.HasIndex(p => p.RsvpStatus)
            .HasDatabaseName("ix_activity_participants_rsvp_status");

        builder.HasIndex(p => p.AttendanceStatus)
            .HasDatabaseName("ix_activity_participants_attendance_status");

        builder.HasIndex(p => p.Role)
            .HasDatabaseName("ix_activity_participants_role");

        // Комбинированные индексы для частых запросов
        builder.HasIndex(p => new { p.ActivityId, p.RsvpStatus })
            .HasDatabaseName("ix_activity_participants_activity_rsvp");

        builder.HasIndex(p => new { p.ActivityId, p.Role })
            .HasDatabaseName("ix_activity_participants_activity_role");

        builder.HasIndex(p => new { p.UserId, p.RsvpStatus })
            .HasDatabaseName("ix_activity_participants_user_rsvp");

        builder.HasIndex(p => new { p.UserId, p.JoinedAt })
            .HasDatabaseName("ix_activity_participants_user_joined");

        builder.HasIndex(p => new { p.ActivityId, p.JoinedAt })
            .HasDatabaseName("ix_activity_participants_activity_joined");

        // Для waitlist — только waitlisted участники
        builder.HasIndex(p => new { p.ActivityId, p.JoinedAt })
            .HasFilter("\"rsvp_status\" = 5") // Waitlisted
            .HasDatabaseName("ix_activity_participants_activity_waitlist");

        // Для attendance — только accepted участники
        builder.HasIndex(p => new { p.ActivityId, p.AttendanceStatus })
            .HasDatabaseName("ix_activity_participants_activity_attendance");
    }
}
