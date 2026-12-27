namespace eMeetup.Modules.Events.Domain.Activities;

public interface IActivityRepository
{
    // === READ ===
    Task<Activity?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Activity?> GetByIdWithParticipantsAsync(Guid id, CancellationToken ct = default);
    Task<Activity?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default);

    Task<List<Activity>> GetByOrganizerAsync(Guid organizerId, CancellationToken ct = default);
    Task<List<Activity>> GetUpcomingAsync(int limit = 20, CancellationToken ct = default);
    Task<List<Activity>> GetByCategoryAsync(int categoryId, CancellationToken ct = default);
    Task<List<Activity>> GetByParticipantAsync(Guid userId, CancellationToken ct = default);

    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
    Task<int> CountByOrganizerAsync(Guid organizerId, CancellationToken ct = default);

    // === WRITE ===
    Task AddAsync(Activity activity, CancellationToken ct = default);
    void Update(Activity activity);
    void Remove(Activity activity);
}
