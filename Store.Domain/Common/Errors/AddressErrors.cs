using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Domain.Common.Errors;
public static class AddressErrors
{
    public static readonly Error IdRequired =
        Error.Validation("Address.IdRequired", "Address id is required.");

    public static readonly Error UserIdRequired =
        Error.Validation("Address.UserIdRequired", "User id is required.");  

    public static readonly Error FirstNameRequired =
        Error.Validation("Address.FirstNameRequired", "Recipient first name is required.");

    public static readonly Error FirstNameTooLong =
        Error.Validation("Address.FirstNameTooLong",
            $"Recipient first name must not exceed {UserAddress.MaxNameLength} characters.");

    public static readonly Error LastNameRequired =
        Error.Validation("Address.LastNameRequired", "Recipient last name is required.");

    public static readonly Error LastNameTooLong =
        Error.Validation("Address.LastNameTooLong",
            $"Recipient last name must not exceed {UserAddress.MaxNameLength} characters.");

    public static readonly Error PhoneRequired =
        Error.Validation("Address.PhoneRequired", "Phone number is required.");

    public static readonly Error PhoneTooLong =
        Error.Validation("Address.PhoneTooLong",
            $"Phone number must not exceed {UserAddress.MaxPhoneLength} characters.");

    public static readonly Error PhoneInvalid =
        Error.Validation("Address.PhoneInvalid", "Phone number format is invalid.");

    public static readonly Error CountryRequired =
        Error.Validation("Address.CountryRequired", "Country is required.");

    public static readonly Error CountryTooLong =
        Error.Validation("Address.CountryTooLong",
            $"Country must not exceed {UserAddress.MaxCountryLength} characters.");

    public static readonly Error CityRequired =
        Error.Validation("Address.CityRequired", "City is required.");

    public static readonly Error CityTooLong =
        Error.Validation("Address.CityTooLong",
            $"City must not exceed {UserAddress.MaxCityLength} characters.");

    public static readonly Error StreetRequired =
        Error.Validation("Address.StreetRequired", "Street is required.");

    public static readonly Error StreetTooLong =
        Error.Validation("Address.StreetTooLong",
            $"Street must not exceed {UserAddress.MaxStreetLength} characters.");

    public static Error NotFound(Guid id) =>
        Error.NotFound("Address.NotFound", $"Address with id '{id}' was not found.");
}
