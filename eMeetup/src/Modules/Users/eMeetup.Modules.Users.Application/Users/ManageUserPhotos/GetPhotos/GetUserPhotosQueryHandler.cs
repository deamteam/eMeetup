using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Users.Domain.Interfaces.Repositories;
using eMeetup.Modules.Users.Domain.Interfaces.Services;
using eMeetup.Modules.Users.Domain.Users;
using Microsoft.Extensions.Logging;

namespace eMeetup.Modules.Users.Application.Users.ManageUserPhotos.GetPhotos;

internal sealed class GetUserPhotosQueryHandler(
    IUserRepository userRepository,
    IUserPhotoUpdateService photoUpdateService,
    ILogger<GetUserPhotosQueryHandler> logger)
    : IQueryHandler<GetUserPhotosQuery, PhotoSummary>
{
    public async Task<Result<PhotoSummary>> Handle(
        GetUserPhotosQuery request,
        CancellationToken cancellationToken)
    {
        // 1. Проверяем, что пользователь существует (и получаем его внутренний ID)
        var user = await userRepository.GetAsync(request.UserId, cancellationToken);

        if (user == null)
        {
            logger.LogWarning("User with UserId {UserId} not found", request.UserId);
            return Result.Failure<PhotoSummary>(UserErrors.NotFound(request.UserId.ToString()));
        }

        // 2. Получаем сводку по фото
        // Внутри сервиса GetPhotoSummaryAsync уже делает все нужные запросы к репозиторию
        var summary = await photoUpdateService.GetPhotoSummaryAsync(user.Id, cancellationToken);

        // 3. Возвращаем результат
        return summary;
    }
}
