using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Application.Abstractions.Data;
using eMeetup.Modules.Events.Domain.Activities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace eMeetup.Modules.Events.Application.Activities.Commands.CreateActivity;

internal sealed class CreateActivityCommandHandler(
    IActivityRepository activityRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreateActivityCommandHandler> logger)
    : IRequestHandler<CreateActivityCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateActivityCommand request, CancellationToken ct)
    {
        try
        {
            logger.LogInformation(
                "Creating activity '{Title}' for organizer {OrganizerId}",
                request.Title,
                request.OrganizerId);

            var result = Activity.CreateStandalone(
                organizerId: request.OrganizerId,
                organizerName: request.OrganizerName,
                organizerAvatarUrl: request.OrganizerAvatarUrl,
                categoryId: request.CategoryId,
                title: request.Title,
                description: request.Description,
                location: request.Location,
                startTime: request.StartTime,
                endTime: request.EndTime,
                maxParticipants: request.MaxParticipants,
                minParticipants: request.MinParticipants,
                isPublic: request.IsPublic,
                requiresApproval: request.RequiresApproval,
                icon: request.Icon,
                color: request.Color);

            if (result.IsFailure)
                return Result.Failure<Guid>(result.Error);

            var activity = result.Value;

            await activityRepository.AddAsync(activity, ct);
            await unitOfWork.SaveChangesAsync(ct);

            logger.LogInformation("Activity created: {ActivityId}", activity.Id);
            return Result.Success(activity.Id);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create activity");
            return Result.Failure<Guid>(ActivityErrors.CreateFailed(ex.Message));
        }
    }
}
