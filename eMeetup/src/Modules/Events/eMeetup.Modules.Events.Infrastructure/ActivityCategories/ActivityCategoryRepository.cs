using eMeetup.Modules.Events.Domain.ActivityCategories;
using eMeetup.Modules.Events.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace eMeetup.Modules.Events.Infrastructure.ActivityCategories;

internal sealed class ActivityCategoryRepository : IActivityCategoryRepository
{
    private readonly EventsDbContext _context;

    public ActivityCategoryRepository(EventsDbContext context)
    {
        _context = context;
    }

    // === READ ===

    public async Task<ActivityCategory?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.ActivityCategories
            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<List<ActivityCategory>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.ActivityCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(ct);
    }

    public async Task<List<ActivityCategory>> GetRootsAsync(CancellationToken ct = default)
    {
        return await _context.ActivityCategories
            .AsNoTracking()
            .Where(c => c.ParentId == null)
            .OrderBy(c => c.Name)
            .ToListAsync(ct);
    }

    public async Task<List<ActivityCategory>> GetChildrenAsync(int parentId, CancellationToken ct = default)
    {
        return await _context.ActivityCategories
            .AsNoTracking()
            .Where(c => c.ParentId == parentId)
            .OrderBy(c => c.Name)
            .ToListAsync(ct);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken ct = default)
    {
        return await _context.ActivityCategories
            .AnyAsync(c => c.Id == id, ct);
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default)
    {
        return await _context.ActivityCategories
            .AnyAsync(c => c.Name == name, ct);
    }

    // === WRITE ===

    public async Task AddAsync(ActivityCategory category, CancellationToken ct = default)
    {
        await _context.ActivityCategories.AddAsync(category, ct);
    }

    public void Update(ActivityCategory category)
    {
        _context.ActivityCategories.Update(category);
    }

    public void Remove(ActivityCategory category)
    {
        _context.ActivityCategories.Remove(category);
    }
}
