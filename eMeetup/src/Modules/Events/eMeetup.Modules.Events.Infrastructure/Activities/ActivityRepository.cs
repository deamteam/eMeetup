using eMeetup.Modules.Events.Domain.Activities;
using eMeetup.Modules.Events.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace eMeetup.Modules.Events.Infrastructure.Activities;

internal sealed class ActivityRepository(EventsDbContext dbContext) : IActivityRepository
{
    // ================================================================
    // === READ ===
    // ================================================================

    public async Task<Activity?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await dbContext.Activities
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<Activity?> GetByIdWithParticipantsAsync(Guid id, CancellationToken ct = default)
    {
        return await dbContext.Activities
            .Include(a => a.Participants)
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<Activity?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default)
    {
        return await dbContext.Activities
            .Include(a => a.Category)
            .Include(a => a.Template)
            .Include(a => a.Participants)
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<List<Activity>> GetByOrganizerAsync(
        Guid organizerId,
        CancellationToken ct = default)
    {
        return await dbContext.Activities
            .AsNoTracking()
            .Where(a => a.OrganizerId == organizerId)
            .OrderByDescending(a => a.StartTime)
            .ToListAsync(ct);
    }

    public async Task<List<Activity>> GetUpcomingAsync(
        int limit = 20,
        CancellationToken ct = default)
    {
        var now = DateTimeOffset.UtcNow;

        return await dbContext.Activities
            .AsNoTracking()
            .Where(a => a.StartTime >= now)
            .Where(a => a.Status == ActivityStatus.Scheduled)
            .Where(a => a.IsPublic)
            .OrderBy(a => a.StartTime)
            .Take(limit)
            .ToListAsync(ct);
    }

    public async Task<List<Activity>> GetByCategoryAsync(
        int categoryId,
        CancellationToken ct = default)
    {
        return await dbContext.Activities
            .AsNoTracking()
            .Where(a => a.CategoryId == categoryId)
            .Where(a => a.Status != ActivityStatus.Cancelled)
            .OrderBy(a => a.StartTime)
            .ToListAsync(ct);
    }

    public async Task<List<Activity>> GetByParticipantAsync(
        Guid userId,
        CancellationToken ct = default)
    {
        return await dbContext.Activities
            .AsNoTracking()
            .Where(a => a.Participants.Any(p => p.UserId == userId))
            .OrderBy(a => a.StartTime)
            .ToListAsync(ct);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
    {
        return await dbContext.Activities
            .AnyAsync(a => a.Id == id, ct);
    }

    public async Task<int> CountByOrganizerAsync(
        Guid organizerId,
        CancellationToken ct = default)
    {
        return await dbContext.Activities
            .CountAsync(a => a.OrganizerId == organizerId, ct);
    }

    // ================================================================
    // === WRITE ===
    // ================================================================

    public async Task AddAsync(Activity activity, CancellationToken ct = default)
    {
        await dbContext.Activities.AddAsync(activity, ct);
    }

    public void Update(Activity activity)
    {
        dbContext.Activities.Update(activity);
    }

    public void Remove(Activity activity)
    {
        dbContext.Activities.Remove(activity);
    }
}
