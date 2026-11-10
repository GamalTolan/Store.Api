using FluentValidation;
using Store.Application.Identity.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Validators;

public class LoginCommandValidator :AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .WithErrorCode("Identity.Email.Invalid")
            .WithMessage("A valid email is required.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithErrorCode("Identity.Password.Required")
            .WithMessage("Password is required.");
    }
}
