using eMeetup.Common.Domain;
using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Abstractions.Authentication;
using eMeetup.Modules.Events.Application.Activities.Commands.MarkAttendance;
using eMeetup.Modules.Events.Domain.Activities;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace eMeetup.Modules.Events.Presentation.Activities;

internal sealed class MarkAttendanceEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("activities/{id:guid}/participants/{userId:guid}/attendance", async (
            Guid id,
            Guid userId,
            Request request,
            IOrganizerContext organizerContext,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(new MarkAttendanceCommand
            {
                ActivityId = id,
                OrganizerId = organizerContext.OrganizerId,
                TargetUserId = userId,
                AttendanceStatus = request.AttendanceStatus,
                Note = request.Note
            }, cancellationToken);

            return result.Match(
                () => Results.Ok(new { Message = "Attendance marked successfully" }),
                error => ApiResults.Problem(error));
        })
        .RequireAuthorization(Permissions.ModifyActivities)
        .WithTags(Tags.Activities)
        .WithName("MarkAttendance");
    }

    internal sealed class Request
    {
        public AttendanceStatus AttendanceStatus { get; init; }
        public string? Note { get; init; }
    }
}
