using eMeetup.Modules.Events.Domain.Activities;
using FluentValidation;

namespace eMeetup.Modules.Events.Application.Activities.Commands.ChangeRsvp;

internal sealed class ChangeRsvpCommandValidator : AbstractValidator<ChangeRsvpCommand>
{
    public ChangeRsvpCommandValidator()
    {
        RuleFor(x => x.ActivityId)
            .NotEmpty().WithMessage("ActivityId is required");

        RuleFor(x => x.RsvpStatus)
            .Must(s => s is RsvpStatus.Accepted or RsvpStatus.Declined or RsvpStatus.Maybe)
            .WithMessage("RSVP status must be Accepted, Declined, or Maybe");

        RuleFor(x => x.Message)
            .MaximumLength(500).WithMessage("Message cannot exceed 500 characters")
            .When(x => x.Message is not null);
    }
}
