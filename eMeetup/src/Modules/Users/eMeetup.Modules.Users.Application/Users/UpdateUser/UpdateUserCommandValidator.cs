using System;
using System.Collections.Generic;
using System.Text;
using eMeetup.Modules.Users.Application.Users.RegisterUser;
using FluentValidation;

namespace eMeetup.Modules.Users.Application.Users.UpdateUser
{
    internal sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {

        public UpdateUserCommandValidator()
        {
            RuleFor(x => x.Bio)
            .MaximumLength(500).WithMessage("Bio cannot exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Bio));
        }
    }
}
