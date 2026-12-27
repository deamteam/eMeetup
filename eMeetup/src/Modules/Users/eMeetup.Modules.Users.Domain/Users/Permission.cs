namespace eMeetup.Modules.Users.Domain.Users;
public sealed class Permission
{
    // ================================================================
    // === READ (доступно Guest) ===
    // ================================================================
    public static readonly Permission GetUser = new("users:read");
    public static readonly Permission GetTags = new("tags:read");
    public static readonly Permission GetActivities = new("activities:read");
    public static readonly Permission SearchActivities = new("activities:search");
    public static readonly Permission GetTemplates = new("templates:read");

    // ================================================================
    // === WRITE (только Member после заполнения профиля) ===
    // ================================================================
    public static readonly Permission ModifyUser = new("users:update");
    public static readonly Permission ModifyActivities = new("activities:update");
    public static readonly Permission ModifyTemplates = new("templates:update");
    // ================================================================
    // === ADMIN ===
    // ================================================================
    public static readonly Permission GetEventStatistics = new("event-statistics:read");

    public Permission(string code)
    {
        Code = code;
    }

    public string Code { get; }
}
