using eMeetup.Common.Infrastructure.Inbox;
using eMeetup.Common.Infrastructure.Outbox;
using eMeetup.Modules.Events.Application.Abstractions.Data;
using eMeetup.Modules.Events.Domain.Activities;
using eMeetup.Modules.Events.Domain.ActivityCategories;
using eMeetup.Modules.Events.Domain.ActivityParticipants;
using eMeetup.Modules.Events.Domain.Templates;
using eMeetup.Modules.Events.Infrastructure.Activities;
using eMeetup.Modules.Events.Infrastructure.ActivityCategories;
using eMeetup.Modules.Events.Infrastructure.ActivityParticipants;
using eMeetup.Modules.Events.Infrastructure.Templates;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace eMeetup.Modules.Events.Infrastructure.Database;
//AddActivityCategories
//Add-Migration InitialMigration -Context EventsDbContext -Project eMeetup.Modules.Events.Infrastructure -OutputDir Database\Migrations
// update-database -Context EventsDbContext
public sealed class EventsDbContext(DbContextOptions<EventsDbContext> options) : DbContext(options), IUnitOfWork
{
    // === DB SETS ===

    internal DbSet<Activity> Activities { get; set; }
    internal DbSet<ActivityParticipant> ActivityParticipants { get; set; }
    internal DbSet<ActivityTemplate> ActivityTemplates { get; set; }
    internal DbSet<ActivityCategory> ActivityCategories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Events);

        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());

        ///modelBuilder.ApplyConfiguration(new LocationConfiguration());
        modelBuilder.ApplyConfiguration(new ActivityConfiguration());
        modelBuilder.ApplyConfiguration(new ActivityParticipantConfiguration());
        modelBuilder.ApplyConfiguration(new ActivityTemplateConfiguration());
        modelBuilder.ApplyConfiguration(new ActivityCategoryConfiguration());                    
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder
            .Properties<DateTimeOffset>()
            .HaveConversion<DateTimeOffsetToUtcConverter>();
    }

    internal sealed class DateTimeOffsetToUtcConverter : ValueConverter<DateTimeOffset, DateTimeOffset>
    {
        public DateTimeOffsetToUtcConverter()
            : base(v => v.ToUniversalTime(), v => v) { }
    }
}
