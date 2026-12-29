using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Domain.Activities;
using eMeetup.Modules.Events.Domain.ActivityCategories;

namespace eMeetup.Modules.Events.Domain.Templates;

public sealed class ActivityTemplate : Entity
{
    // === IDENTITY ===
    public Guid Id { get; private set; }

    // === ORGANIZER ===
    public Guid OrganizerId { get; private set; }

    // === CONTENT ===
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string? Icon { get; private set; }
    public string? Color { get; private set; }

    // === CATEGORY ===
    public int CategoryId { get; private set; }
    public ActivityCategory Category { get; private set; } = null!;

    // === LOCATION ===
    public Location Location { get; private set; } = null!;

    // === CAPACITY ===
    public int? MaxParticipants { get; private set; }
    public int? MinParticipants { get; private set; }

    // === META ===
    public bool IsActive { get; private set; }
    public int UsageCount { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    public Guid? SourceActivityId { get; private set; }

    private ActivityTemplate() { } // EF Core

    private ActivityTemplate(
        Guid id,
        Guid organizerId,
        string title,
        string? description,
        int categoryId,
        Location location,
        int? maxParticipants,
        int? minParticipants,
        string? icon,
        string? color,
        Guid? sourceActivityId)
    {
        Id = id;
        OrganizerId = organizerId;
        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        CategoryId = categoryId;
        Location = location;
        MaxParticipants = maxParticipants;
        MinParticipants = minParticipants;
        Icon = icon;
        Color = color;
        IsActive = true;
        UsageCount = 0;
        CreatedAt = DateTimeOffset.UtcNow;
        SourceActivityId = sourceActivityId;
    }

    // === FACTORY ===

    public static Result<ActivityTemplate> Create(
        Guid organizerId,
        string title,
        string? description,
        int categoryId,
        Location location,
        int? maxParticipants = null,
        int? minParticipants = null,
        string? icon = null,
        string? color = null,
        Guid? sourceActivityId = null)
    {
        if (organizerId == Guid.Empty)
            return Result.Failure<ActivityTemplate>(ActivityTemplateErrors.InvalidOrganizerId);

        if (string.IsNullOrWhiteSpace(title))
            return Result.Failure<ActivityTemplate>(ActivityTemplateErrors.InvalidTitle);

        var trimmedTitle = title.Trim();

        if (trimmedTitle.Length < 3)
            return Result.Failure<ActivityTemplate>(ActivityTemplateErrors.TitleTooShort(3));

        if (trimmedTitle.Length > 200)
            return Result.Failure<ActivityTemplate>(ActivityTemplateErrors.TitleTooLong(200));

        if (description?.Length > 5000)
            return Result.Failure<ActivityTemplate>(ActivityTemplateErrors.DescriptionTooLong(5000));

        if (categoryId <= 0)
            return Result.Failure<ActivityTemplate>(ActivityTemplateErrors.InvalidCategoryId);

        if (location is null)
            return Result.Failure<ActivityTemplate>(ActivityTemplateErrors.LocationRequired);

        if (maxParticipants.HasValue && maxParticipants < 1)
            return Result.Failure<ActivityTemplate>(ActivityTemplateErrors.InvalidMaxParticipants);

        if (minParticipants.HasValue && minParticipants < 1)
            return Result.Failure<ActivityTemplate>(ActivityTemplateErrors.InvalidMinParticipants);

        if (minParticipants.HasValue && maxParticipants.HasValue && minParticipants > maxParticipants)
            return Result.Failure<ActivityTemplate>(ActivityTemplateErrors.MinGreaterThanMax);

        var template = new ActivityTemplate(
            Guid.NewGuid(),
            organizerId,
            title,
            description,
            categoryId,
            location,
            maxParticipants,
            minParticipants,
            icon,
            color,
            sourceActivityId);

        template.Raise(new ActivityTemplateCreatedDomainEvent(template.Id, organizerId));
        return Result.Success(template);
    }

    public static Result<ActivityTemplate> CreateFromActivity(Activity activity)
    {
        if (activity is null)
            return Result.Failure<ActivityTemplate>(ActivityTemplateErrors.ActivityRequired);

        return Create(
            organizerId: activity.OrganizerId,
            title: activity.Title,
            description: activity.Description,
            categoryId: activity.CategoryId,
            location: activity.Location,
            maxParticipants: activity.MaxParticipants,
            minParticipants: activity.MinParticipants,
            icon: activity.Icon,
            color: activity.Color,
            sourceActivityId: activity.Id);
    }

    // === UPDATE ===

    public Result Update(
        string title,
        string description,
        int categoryId,
        Location location,
        int? maxParticipants = null,
        int? minParticipants = null,
        string? icon = null,
        string? color = null)
    {
        if (!IsActive)
            return Result.Failure(ActivityTemplateErrors.TemplateInactive);

        if (string.IsNullOrWhiteSpace(title))
            return Result.Failure(ActivityTemplateErrors.InvalidTitle);

        if (title.Trim().Length > 200)
            return Result.Failure(ActivityTemplateErrors.TitleTooLong(200));

        if (description?.Length > 5000)
            return Result.Failure(ActivityTemplateErrors.DescriptionTooLong(5000));

        if (categoryId <= 0)
            return Result.Failure(ActivityTemplateErrors.InvalidCategoryId);

        if (location is null)
            return Result.Failure(ActivityTemplateErrors.LocationRequired);

        if (maxParticipants.HasValue && maxParticipants < 1)
            return Result.Failure(ActivityTemplateErrors.InvalidMaxParticipants);

        if (minParticipants.HasValue && maxParticipants.HasValue && minParticipants > maxParticipants)
            return Result.Failure(ActivityTemplateErrors.MinGreaterThanMax);

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        CategoryId = categoryId;
        Location = location;
        MaxParticipants = maxParticipants;
        MinParticipants = minParticipants;
        Icon = icon;
        Color = color ?? Color;
        UpdatedAt = DateTimeOffset.UtcNow;

        Raise(new ActivityTemplateUpdatedDomainEvent(Id, OrganizerId));
        return Result.Success();
    }

    // === USAGE ===

    public void IncrementUsage()
    {
        UsageCount++;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public Result Activate()
    {
        if (IsActive)
            return Result.Failure(ActivityTemplateErrors.AlreadyActive);

        IsActive = true;
        UpdatedAt = DateTimeOffset.UtcNow;
        return Result.Success();
    }

    public Result Deactivate()
    {
        if (!IsActive)
            return Result.Failure(ActivityTemplateErrors.AlreadyInactive);

        IsActive = false;
        UpdatedAt = DateTimeOffset.UtcNow;
        Raise(new ActivityTemplateDeactivatedDomainEvent(Id, OrganizerId));
        return Result.Success();
    }

    public override string ToString() => Title;
}
