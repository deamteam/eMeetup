using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Application.Abstractions.Data;
using eMeetup.Modules.Events.Domain.Activities;
using Microsoft.Extensions.Logging;

namespace eMeetup.Modules.Events.Application.Activities.Commands.CloseActivity;

internal sealed class CompleteActivityCommandHandler(
    IActivityRepository activityRepository,
    IUnitOfWork unitOfWork,
    ILogger<CompleteActivityCommandHandler> logger)
    : ICommandHandler<CompleteActivityCommand>
{
    public async Task<Result> Handle(
        CompleteActivityCommand request,
        CancellationToken cancellationToken)
    {
        var activity = await activityRepository.GetByIdWithParticipantsAsync(
            request.ActivityId, cancellationToken);

        if (activity is null)
            return Result.Failure(ActivityErrors.NotFound(request.ActivityId));

        if (!activity.IsOrganizer(request.OrganizerId))
            return Result.Failure(ActivityErrors.NotOwner);

        // Закрытие: InProgress → Completed (или Scheduled → Completed, если принудительно)
        var result = activity.Complete();
        if (result.IsFailure)
            return result;

        activityRepository.Update(activity);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Activity {ActivityId} closed by organizer {OrganizerId}",
            activity.Id,
            request.OrganizerId);

        return Result.Success();
    }
}
