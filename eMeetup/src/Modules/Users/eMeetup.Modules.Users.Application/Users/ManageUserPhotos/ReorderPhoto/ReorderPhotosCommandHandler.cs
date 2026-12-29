using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Users.Application.Abstractions.Data;
using eMeetup.Modules.Users.Domain.Interfaces.Repositories;
using eMeetup.Modules.Users.Domain.Interfaces.Services;
using eMeetup.Modules.Users.Domain.Users;

namespace eMeetup.Modules.Users.Application.Users.ManageUserPhotos.ReorderPhoto;

internal sealed class ReorderPhotosCommandHandler(
    IUserRepository userRepository,
    IUserPhotoUpdateService photoUpdateService,
    IUnitOfWork unitOfWork)
    : ICommandHandler<ReorderPhotosCommand>
{
    public async Task<Result> Handle(ReorderPhotosCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdentityIdAsync(request.IdentityId, cancellationToken);
        if (user == null) return Result.Failure(UserErrors.NotFoundByIdentity(request.IdentityId));

        var result = await photoUpdateService.ReorderPhotosAsync(user.Id, request.PhotoIds, cancellationToken);
        if (result.IsFailure) return result;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

