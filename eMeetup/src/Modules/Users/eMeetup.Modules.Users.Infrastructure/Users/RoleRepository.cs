using eMeetup.Modules.Users.Domain.Interfaces.Repositories;
using eMeetup.Modules.Users.Domain.Users;
using eMeetup.Modules.Users.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace eMeetup.Modules.Users.Infrastructure.Users;

internal sealed class RoleRepository(UsersDbContext context, ILogger<RoleRepository> logger) : IRoleRepository
{
    private readonly UsersDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly ILogger<RoleRepository> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public async Task<Role?> GetByNameAsync(string name, CancellationToken ct = default)
    {
        return await context.Roles
            .FirstOrDefaultAsync(r => r.Name == name, ct);
    }

    public async Task<List<Role>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Roles.ToListAsync(ct);
    }
}
