using FluentValidation;

namespace eMeetup.Modules.Events.Application.Templates.Commands.UpdateTemplate;

internal sealed class UpdateTemplateCommandValidator : AbstractValidator<UpdateTemplateCommand>
{
    public UpdateTemplateCommandValidator()
    {
        RuleFor(x => x.TemplateId)
            .NotEmpty().WithMessage("TemplateId is required");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MinimumLength(3).WithMessage("Title must be at least 3 characters")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(5000).WithMessage("Description cannot exceed 5000 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Category is required");

        RuleFor(x => x.Location)
            .NotNull().WithMessage("Location is required");

        RuleFor(x => x.MaxParticipants)
            .GreaterThan(0).WithMessage("MaxParticipants must be greater than 0")
            .When(x => x.MaxParticipants.HasValue);

        RuleFor(x => x.MinParticipants)
            .GreaterThan(0).WithMessage("MinParticipants must be greater than 0")
            .When(x => x.MinParticipants.HasValue);

        RuleFor(x => x)
            .Must(x => !x.MinParticipants.HasValue || !x.MaxParticipants.HasValue
                       || x.MinParticipants <= x.MaxParticipants)
            .WithMessage("MinParticipants cannot exceed MaxParticipants");

        RuleFor(x => x.Icon)
            .MaximumLength(50).WithMessage("Icon cannot exceed 50 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Icon));

        RuleFor(x => x.Color)
            .MaximumLength(20).WithMessage("Color cannot exceed 20 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Color));
    }
}
