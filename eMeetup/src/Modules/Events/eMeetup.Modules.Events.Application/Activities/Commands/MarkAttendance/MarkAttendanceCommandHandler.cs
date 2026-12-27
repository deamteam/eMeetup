using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Application.Abstractions.Data;
using eMeetup.Modules.Events.Domain.Activities;
using Microsoft.Extensions.Logging;

namespace eMeetup.Modules.Events.Application.Activities.Commands.MarkAttendance;

internal sealed class MarkAttendanceCommandHandler(
    IActivityRepository activityRepository,
    IUnitOfWork unitOfWork,
    ILogger<MarkAttendanceCommandHandler> logger)
    : ICommandHandler<MarkAttendanceCommand>
{
    public async Task<Result> Handle(
        MarkAttendanceCommand request,
        CancellationToken cancellationToken)
    {
        var activity = await activityRepository.GetByIdWithParticipantsAsync(
            request.ActivityId, cancellationToken);

        if (activity is null)
            return Result.Failure(ActivityErrors.NotFound(request.ActivityId));

        // Только организатор может проставлять attendance
        if (!activity.IsOrganizer(request.OrganizerId))
            return Result.Failure(ActivityErrors.NotOwner);

        // Attendance можно проставить только после Start (InProgress) или после Close (Completed)
        if (activity.Status != ActivityStatus.InProgress &&
            activity.Status != ActivityStatus.Completed)
        {
            return Result.Failure(ActivityErrors.CannotMarkAttendance);
        }

        var result = activity.MarkAttendance(
            request.TargetUserId,
            request.AttendanceStatus,
            request.Note);

        if (result.IsFailure)
            return result;

        activityRepository.Update(activity);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Attendance {Status} marked for user {UserId} in activity {ActivityId} by {OrganizerId}",
            request.AttendanceStatus,
            request.TargetUserId,
            activity.Id,
            request.OrganizerId);

        return Result.Success();
    }
}
