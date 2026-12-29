using eMeetup.Modules.Events.Domain.Activities;
using FluentValidation;

namespace eMeetup.Modules.Events.Application.Activities.Commands.MarkAttendance;

internal sealed class MarkAttendanceCommandValidator : AbstractValidator<MarkAttendanceCommand>
{
    public MarkAttendanceCommandValidator()
    {
        RuleFor(x => x.ActivityId).NotEmpty();
        RuleFor(x => x.TargetUserId).NotEmpty();

        RuleFor(x => x.AttendanceStatus)
            .Must(s => s is AttendanceStatus.Attended
                       or AttendanceStatus.NoShow
                       or AttendanceStatus.Late
                       or AttendanceStatus.LeftEarly)
            .WithMessage("Attendance status must be Attended, NoShow, Late, or LeftEarly");

        RuleFor(x => x.Note)
            .MaximumLength(500)
            .When(x => x.Note is not null);
    }
}
