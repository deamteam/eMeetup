using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Application.Abstractions.Data;
using eMeetup.Modules.Events.Domain.Activities;
using eMeetup.Modules.Events.Domain.ActivityParticipants;
using Microsoft.Extensions.Logging;

namespace eMeetup.Modules.Events.Application.Activities.Commands.ChangeRsvp;

internal sealed class ChangeRsvpCommandHandler(
    IActivityRepository activityRepository,
    IUnitOfWork unitOfWork,
    ILogger<ChangeRsvpCommandHandler> logger)
    : ICommandHandler<ChangeRsvpCommand>
{
    public async Task<Result> Handle(
        ChangeRsvpCommand request,
        CancellationToken cancellationToken)
    {
        var activity = await activityRepository.GetByIdWithParticipantsAsync(
            request.ActivityId, cancellationToken);

        if (activity is null)
            return Result.Failure(ActivityErrors.NotFound(request.ActivityId));

        // Участник может менять только свой RSVP
        if (!activity.HasParticipant(request.UserId))
            return Result.Failure(ActivityParticipantErrors.NotFoundByUser(
                request.ActivityId, request.UserId));

        var result = activity.UpdateParticipantRsvp(
            request.UserId,
            request.RsvpStatus,
            request.Message);

        if (result.IsFailure)
            return result;

        activityRepository.Update(activity);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "User {UserId} changed RSVP to {Status} for activity {ActivityId}",
            request.UserId,
            request.RsvpStatus,
            activity.Id);

        return Result.Success();
    }
}
