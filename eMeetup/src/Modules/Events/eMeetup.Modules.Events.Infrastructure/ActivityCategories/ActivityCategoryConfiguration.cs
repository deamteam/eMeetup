using eMeetup.Modules.Events.Domain.ActivityCategories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eMeetup.Modules.Events.Infrastructure.ActivityCategories;

internal sealed class ActivityCategoryConfiguration : IEntityTypeConfiguration<ActivityCategory>
{
    public void Configure(EntityTypeBuilder<ActivityCategory> builder)
    {
        builder.ToTable("activity_categories", "events");

        // === PRIMARY KEY ===
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        // === PROPERTIES ===
        builder.Property(c => c.Name).IsRequired().HasMaxLength(100).HasColumnName("name");
        builder.Property(c => c.Slug).IsRequired().HasMaxLength(100).HasColumnName("slug");
        builder.Property(c => c.Description).HasMaxLength(500).HasColumnName("description");
        builder.Property(c => c.Icon).HasMaxLength(50).HasColumnName("icon");
        builder.Property(c => c.Color).HasMaxLength(7).HasColumnName("color");
        builder.Property(c => c.ParentId).HasColumnName("parent_id");
        builder.Property(c => c.DisplayOrder).IsRequired().HasDefaultValue(0).HasColumnName("display_order");
        builder.Property(c => c.Status).IsRequired().HasConversion<int>()
            .HasSentinel(ActivityCategoryStatus.Active)
            .HasDefaultValue(ActivityCategoryStatus.Active)
            .HasColumnName("status");
        builder.Property(c => c.IsSystem).IsRequired().HasDefaultValue(false).HasColumnName("is_system");
        builder.Property(c => c.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_at");
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");

        // === RELATIONSHIPS ===
        builder.HasOne(c => c.Parent)
            .WithMany(c => c.Children)
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        // === INDEXES ===
        builder.HasIndex(c => c.Name).HasDatabaseName("ix_activity_categories_name");
        builder.HasIndex(c => c.Slug).IsUnique().HasDatabaseName("ix_activity_categories_slug");
        builder.HasIndex(c => c.ParentId).HasDatabaseName("ix_activity_categories_parent_id");
        builder.HasIndex(c => c.Status).HasDatabaseName("ix_activity_categories_status");
        builder.HasIndex(c => c.DisplayOrder).HasDatabaseName("ix_activity_categories_display_order");
        builder.HasIndex(c => new { c.Status, c.DisplayOrder })
            .HasDatabaseName("ix_activity_categories_status_display_order");

        // === SEED ===
        builder.HasData(ActivityCategorySeedData.GetSeedCategories());
    }
}
