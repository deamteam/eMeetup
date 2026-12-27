using eMeetup.Common.Application.Messaging;
using eMeetup.Modules.Events.Domain.Activities;

namespace eMeetup.Modules.Events.Application.Activities.Commands.MarkAttendance;

public sealed record MarkAttendanceCommand : ICommand
{
    public Guid ActivityId { get; init; }
    public Guid OrganizerId { get; init; }
    public Guid TargetUserId { get; init; }
    public AttendanceStatus AttendanceStatus { get; init; }
    public string? Note { get; init; }
}
