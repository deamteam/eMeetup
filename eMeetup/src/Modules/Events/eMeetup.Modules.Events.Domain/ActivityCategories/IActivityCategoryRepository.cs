namespace eMeetup.Modules.Events.Domain.ActivityCategories;

public interface IActivityCategoryRepository
{
    // === READ ===
    Task<ActivityCategory?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<ActivityCategory>> GetAllAsync(CancellationToken ct = default);
    Task<List<ActivityCategory>> GetRootsAsync(CancellationToken ct = default);
    Task<List<ActivityCategory>> GetChildrenAsync(int parentId, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);

    // === WRITE ===
    Task AddAsync(ActivityCategory category, CancellationToken ct = default);
    void Update(ActivityCategory category);
    void Remove(ActivityCategory category);
}
