using Store.Domain.Common;
using Store.Domain.Common.Errors;
using System.Text.RegularExpressions;

namespace Store.Domain.Entities;

public class UserAddress : BaseEntity
{
    public const int MaxNameLength = 100;
    public const int MaxPhoneLength = 20;
    public const int MaxCountryLength = 100;
    public const int MaxCityLength = 100;
    public const int MaxStreetLength = 200;
    private static readonly Regex PhoneRegex =
        new(@"^\+?[0-9]{7,15}$", RegexOptions.Compiled);

    private UserAddress()
    {

    }

    public Guid UserId { get; private set; }
    public string RecipientFirstName { get; private set; } = null!;
    public string RecipientLastName { get; private set; } = null!;
    public string PhoneNumber { get; private set; } = null!;
    public string Country { get; private set; } = null!;
    public string City { get; private set; } = null!;
    public string Street { get; private set; } = null!;
    public bool IsDefaultShipping { get; private set; }

    public static Result<UserAddress> Create(
       Guid id,
       Guid userId,
       string recipientFirstName,
       string recipientLastName,
       string phoneNumber,
       string country,
       string city,
       string street,
       bool isDefaultShipping = false)
    {
        if (id == Guid.Empty)
            return Result<UserAddress>.Failure(AddressErrors.IdRequired);

        if (userId == Guid.Empty)
            return Result<UserAddress>.Failure(AddressErrors.UserIdRequired);

        recipientFirstName = recipientFirstName?.Trim() ?? string.Empty;
        recipientLastName = recipientLastName?.Trim() ?? string.Empty;
        phoneNumber = phoneNumber?.Trim() ?? string.Empty;
        country = country?.Trim() ?? string.Empty;
        city = city?.Trim() ?? string.Empty;
        street = street?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(recipientFirstName))
            return Result<UserAddress>.Failure(AddressErrors.FirstNameRequired);
        if (recipientFirstName.Length > MaxNameLength)
            return Result<UserAddress>.Failure(AddressErrors.FirstNameTooLong);

        if (string.IsNullOrWhiteSpace(recipientLastName))
            return Result<UserAddress>.Failure(AddressErrors.LastNameRequired);
        if (recipientLastName.Length > MaxNameLength)
            return Result<UserAddress>.Failure(AddressErrors.LastNameTooLong);

        if (string.IsNullOrWhiteSpace(phoneNumber))
            return Result<UserAddress>.Failure(AddressErrors.PhoneRequired);
        if (phoneNumber.Length > MaxPhoneLength)
            return Result<UserAddress>.Failure(AddressErrors.PhoneTooLong);
        if (!PhoneRegex.IsMatch(phoneNumber.Replace(" ", "").Replace("-", "")))
            return Result<UserAddress>.Failure(AddressErrors.PhoneInvalid);

        if (string.IsNullOrWhiteSpace(country))
            return Result<UserAddress>.Failure(AddressErrors.CountryRequired);
        if (country.Length > MaxCountryLength)
            return Result<UserAddress>.Failure(AddressErrors.CountryTooLong);

        if (string.IsNullOrWhiteSpace(city))
            return Result<UserAddress>.Failure(AddressErrors.CityRequired);
        if (city.Length > MaxCityLength)
            return Result<UserAddress>.Failure(AddressErrors.CityTooLong);

        if (string.IsNullOrWhiteSpace(street))
            return Result<UserAddress>.Failure(AddressErrors.StreetRequired);
        if (street.Length > MaxStreetLength)
            return Result<UserAddress>.Failure(AddressErrors.StreetTooLong);

        var address = new UserAddress
        {
            UserId = userId,
            RecipientFirstName = recipientFirstName,
            RecipientLastName = recipientLastName,
            PhoneNumber = phoneNumber,
            Country = country,
            City = city,
            Street = street,
            IsDefaultShipping = isDefaultShipping
        };

        return Result<UserAddress>.Success(address);
    }

}
