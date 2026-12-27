using System;
using System.Collections.Generic;
using System.Text;

namespace eMeetup.Modules.Events.Domain.Templates;

public interface IActivityTemplateRepository
{
    // === READ ===
    Task<ActivityTemplate?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ActivityTemplate?> GetByIdWithCategoryAsync(Guid id, CancellationToken ct = default);

    Task<List<ActivityTemplate>> GetByOrganizerAsync(Guid organizerId, CancellationToken ct = default);
    Task<List<ActivityTemplate>> GetPublicActiveAsync(int limit = 20, CancellationToken ct = default);
    Task<List<ActivityTemplate>> GetByCategoryAsync(int categoryId, CancellationToken ct = default);

    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
    Task<int> CountByOrganizerAsync(Guid organizerId, CancellationToken ct = default);

    // === WRITE ===
    Task AddAsync(ActivityTemplate template, CancellationToken ct = default);
    void Update(ActivityTemplate template);
    void Remove(ActivityTemplate template);
}
