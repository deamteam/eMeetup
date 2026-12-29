using eMeetup.Modules.Events.Domain.Templates;
using eMeetup.Modules.Events.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace eMeetup.Modules.Events.Infrastructure.Templates;

internal sealed class ActivityTemplateRepository(EventsDbContext dbContext) : IActivityTemplateRepository
{
    public async Task<ActivityTemplate?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await dbContext.ActivityTemplates
            .FirstOrDefaultAsync(t => t.Id == id, ct);
    }

    public async Task<ActivityTemplate?> GetByIdWithCategoryAsync(Guid id, CancellationToken ct = default)
    {
        return await dbContext.ActivityTemplates
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id, ct);
    }

    public async Task<List<ActivityTemplate>> GetByOrganizerAsync(
        Guid organizerId,
        CancellationToken ct = default)
    {
        return await dbContext.ActivityTemplates
            .AsNoTracking()
            .Where(t => t.OrganizerId == organizerId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<List<ActivityTemplate>> GetPublicActiveAsync(
        int limit = 20,
        CancellationToken ct = default)
    {
        return await dbContext.ActivityTemplates
            .AsNoTracking()
            .Where(t => t.IsActive)
            .OrderByDescending(t => t.UsageCount)
            .ThenByDescending(t => t.CreatedAt)
            .Take(limit)
            .ToListAsync(ct);
    }

    public async Task<List<ActivityTemplate>> GetByCategoryAsync(
        int categoryId,
        CancellationToken ct = default)
    {
        return await dbContext.ActivityTemplates
            .AsNoTracking()
            .Where(t => t.CategoryId == categoryId && t.IsActive)
            .OrderByDescending(t => t.UsageCount)
            .ToListAsync(ct);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
    {
        return await dbContext.ActivityTemplates
            .AnyAsync(t => t.Id == id, ct);
    }

    public async Task<int> CountByOrganizerAsync(
        Guid organizerId,
        CancellationToken ct = default)
    {
        return await dbContext.ActivityTemplates
            .CountAsync(t => t.OrganizerId == organizerId, ct);
    }

    public async Task AddAsync(ActivityTemplate template, CancellationToken ct = default)
    {
        await dbContext.ActivityTemplates.AddAsync(template, ct);
    }

    public void Update(ActivityTemplate template)
    {
        dbContext.ActivityTemplates.Update(template);
    }

    public void Remove(ActivityTemplate template)
    {
        dbContext.ActivityTemplates.Remove(template);
    }
}
