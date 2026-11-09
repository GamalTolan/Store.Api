using FluentValidation;
using Store.Application.Identity.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Validators;

public sealed class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>
{
    public ConfirmEmailCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .WithErrorCode("Identity.Email.Invalid")
            .WithMessage("A valid email is required.");

        RuleFor(x => x.Code)
            .NotEmpty()
            .Length(4, 10)
            .WithErrorCode("Identity.Code.Invalid")
            .WithMessage("Verification code is required.");
    }
}
