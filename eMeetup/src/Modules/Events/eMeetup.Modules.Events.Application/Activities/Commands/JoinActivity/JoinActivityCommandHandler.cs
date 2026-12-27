using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Application.Abstractions.Data;
using eMeetup.Modules.Events.Domain.Activities;
using Microsoft.Extensions.Logging;

namespace eMeetup.Modules.Events.Application.Activities.Commands.JoinActivity;

internal sealed class JoinActivityCommandHandler(
    IActivityRepository activityRepository,
    IUnitOfWork unitOfWork,
    ILogger<JoinActivityCommandHandler> logger)
    : ICommandHandler<JoinActivityCommand>
{
    public async Task<Result> Handle(
        JoinActivityCommand request,
        CancellationToken cancellationToken)
    {
        var activity = await activityRepository.GetByIdWithParticipantsAsync(
            request.ActivityId, cancellationToken);

        if (activity is null)
            return Result.Failure(ActivityErrors.NotFound(request.ActivityId));

        var result = activity.AddParticipant(
            request.UserId,
            request.UserDisplayName,
            request.UserAvatarUrl);

        if (result.IsFailure)
            return Result.Failure(result.Error);

        activityRepository.Update(activity);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "User {UserId} joined activity {ActivityId}",
            request.UserId,
            activity.Id);

        return Result.Success();
    }
}
