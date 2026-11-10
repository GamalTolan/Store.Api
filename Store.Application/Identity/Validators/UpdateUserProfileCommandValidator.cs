using FluentValidation;
using Store.Application.Identity.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Validators;

public sealed class UpdateUserProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    public UpdateUserProfileCommandValidator()
    {
        RuleFor(x => x.DisplayName)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.DisplayName))
            .WithErrorCode("Identity.DisplayName.TooLong")
            .WithMessage("Display name cannot exceed 100 characters.");
    }
}
