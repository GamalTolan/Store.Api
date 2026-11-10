using FluentValidation;
using Store.Application.Identity.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Validators
{
    public class AddUserAddressCommandValidator :AbstractValidator<AddUserAddressCommand>
    {
        public AddUserAddressCommandValidator()
        {
            RuleFor(x => x.RecipientFirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.RecipientLastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(32);
            RuleFor(x => x.Country).NotEmpty().MaximumLength(100);
            RuleFor(x => x.City).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Street).NotEmpty().MaximumLength(200);
        }
    }
}
