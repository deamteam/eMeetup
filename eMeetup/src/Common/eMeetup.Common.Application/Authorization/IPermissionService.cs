using eMeetup.Common.Domain;

namespace eMeetup.Common.Application.Authorization;

public interface IPermissionService
{
    Task<Result<PermissionsResponse>> GetUserPermissionsAsync(Guid identityId);
}
