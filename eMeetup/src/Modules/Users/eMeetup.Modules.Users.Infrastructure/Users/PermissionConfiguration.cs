using eMeetup.Modules.Users.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eMeetup.Modules.Users.Infrastructure.Users;

internal sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("permissions");

        builder.HasKey(p => p.Code);

        builder.Property(p => p.Code).HasColumnName("code").HasMaxLength(100);

        builder.HasData(
            // READ
            Permission.GetUser,
            Permission.GetTags,
            Permission.GetActivities,
            Permission.SearchActivities,
            Permission.GetTemplates,
            // WRITE
            Permission.ModifyUser,
            Permission.ModifyActivities,
            Permission.ModifyTemplates,
            // ADMIN
            Permission.GetEventStatistics);

        builder
            .HasMany<Role>()
            .WithMany()
            .UsingEntity(joinBuilder =>
            {
                joinBuilder.ToTable("role_permissions");

                joinBuilder.HasData(
                    // ─────────────── GUEST ───────────────
                    CreateRolePermission(Role.Guest, Permission.GetUser),
                    CreateRolePermission(Role.Guest, Permission.GetTags),
                    CreateRolePermission(Role.Guest, Permission.GetActivities),
                    CreateRolePermission(Role.Guest, Permission.SearchActivities),
                    CreateRolePermission(Role.Guest, Permission.GetTemplates),

                    // ─────────────── MEMBER ───────────────
                    CreateRolePermission(Role.Member, Permission.GetUser),
                    CreateRolePermission(Role.Member, Permission.GetTags),
                    CreateRolePermission(Role.Member, Permission.GetActivities),
                    CreateRolePermission(Role.Member, Permission.SearchActivities),
                    CreateRolePermission(Role.Member, Permission.GetTemplates),
                    CreateRolePermission(Role.Member, Permission.ModifyUser),
                    CreateRolePermission(Role.Member, Permission.ModifyActivities),
                    CreateRolePermission(Role.Member, Permission.ModifyTemplates),

                    // ─────────────── ADMIN ───────────────
                    CreateRolePermission(Role.Administrator, Permission.GetUser),
                    CreateRolePermission(Role.Administrator, Permission.GetTags),
                    CreateRolePermission(Role.Administrator, Permission.GetActivities),
                    CreateRolePermission(Role.Administrator, Permission.SearchActivities),
                    CreateRolePermission(Role.Administrator, Permission.GetTemplates),
                    CreateRolePermission(Role.Administrator, Permission.ModifyUser),
                    CreateRolePermission(Role.Administrator, Permission.ModifyActivities),
                    CreateRolePermission(Role.Administrator, Permission.ModifyTemplates),
                    CreateRolePermission(Role.Administrator, Permission.GetEventStatistics));
            });
    }

    private static object CreateRolePermission(Role role, Permission permission)
    {
        return new
        {
            RoleName = role.Name,
            PermissionCode = permission.Code
        };
    }
}
