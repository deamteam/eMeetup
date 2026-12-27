using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Users.Application.Abstractions.Data;
using eMeetup.Modules.Users.Application.Abstractions.Identity;
using eMeetup.Modules.Users.Domain.Interfaces.Repositories;
using eMeetup.Modules.Users.Domain.Interfaces.Services;
using eMeetup.Modules.Users.Domain.Users;
using Microsoft.Extensions.Logging;

namespace eMeetup.Modules.Users.Application.Users.ManageUserPhotos.DeleteAllUserPhotos;

internal sealed class DeleteAllUserPhotosCommandHandler(
    IUserRepository userRepository,
    IUserPhotoUpdateService photoUpdateService,
    IIdentityProviderService identityProviderService,
    IUnitOfWork unitOfWork,
    ILogger<DeleteAllUserPhotosCommandHandler> logger)
    : ICommandHandler<DeleteAllUserPhotosCommand>
{
    public async Task<Result> Handle(DeleteAllUserPhotosCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetAsync(request.UserId, cancellationToken);
        if (user == null) return Result.Failure(UserErrors.NotFound(request.UserId.ToString()));

        // Явно указываем deleteAll: true
        var photoResult = await photoUpdateService.UpdateUserPhotosAsync(
            user.Id, null, makeFirstPrimary: false, deleteAll: true, cancellationToken);

        if (!photoResult.Success)
            return Result.Failure(UserErrors.PhotoUpdateFailed(string.Join("; ", photoResult.Errors)));

        user.UpdateAvatarUri(null); // Сбрасываем аватар в домене

        // Синхронизация с Keycloak (удаляем picture)
        var keycloakResult = await identityProviderService.SyncAvatarAsync(
            user.IdentityId, null, cancellationToken);

        if (keycloakResult.IsFailure)
        {
            logger.LogError("Keycloak avatar deletion failed for {IdentityId}", user.IdentityId);
            return Result.Failure(keycloakResult.Error);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Удаляем файлы из S3 после успешного коммита
        await photoUpdateService.DeleteFilesAfterCommitAsync(
            photoResult.FilesToDeleteAfterCommit, cancellationToken);

        return Result.Success();
    }
}
