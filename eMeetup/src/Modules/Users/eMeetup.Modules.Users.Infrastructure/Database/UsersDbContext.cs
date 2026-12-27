using eMeetup.Common.Infrastructure.Inbox;
using eMeetup.Common.Infrastructure.Outbox;
using eMeetup.Modules.Users.Application.Abstractions.Data;
using eMeetup.Modules.Users.Domain.Tags;
using eMeetup.Modules.Users.Domain.UserInterests;
using eMeetup.Modules.Users.Domain.Users;
using eMeetup.Modules.Users.Infrastructure.Photos;
using eMeetup.Modules.Users.Infrastructure.Tags;
using eMeetup.Modules.Users.Infrastructure.UserInterests;
using eMeetup.Modules.Users.Infrastructure.Users;
using Microsoft.EntityFrameworkCore;

namespace eMeetup.Modules.Users.Infrastructure.Database;

// классический подход из шаблона Modular Monolith (от Милана Йовановича и др.)
//Add-Migration InitialMigration -Context UsersDbContext -Project eMeetup.Modules.Users.Infrastructure -OutputDir Database\Migrations
// update-database -Context UsersDbContext
public sealed class UsersDbContext(DbContextOptions<UsersDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<UserPhoto> UserPhotos { get; set; }
    public DbSet<UserInterest> UserInterests { get; set; }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Все DateTimeOffset → timestamptz (PostgreSQL)
        configurationBuilder.Properties<DateTimeOffset>()
            .HaveColumnType("timestamptz");

        // Все nullable DateTimeOffset → timestamptz
        configurationBuilder.Properties<DateTimeOffset?>()
            .HaveColumnType("timestamptz");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Users);

        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());

        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new UserPhotoConfiguration());
        modelBuilder.ApplyConfiguration(new UserInterestConfiguration());
        modelBuilder.ApplyConfiguration(new RoleConfiguration());
        modelBuilder.ApplyConfiguration(new PermissionConfiguration());
        modelBuilder.ApplyConfiguration(new TagGroupConfiguration());
        modelBuilder.ApplyConfiguration(new TagConfiguration());      
    }
}
