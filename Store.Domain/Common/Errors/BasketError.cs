using Store.Domain.Entities;

namespace Store.Domain.Common.Errors;

public class BasketError
{
    public static readonly Error GuestBuyerIdRequired =
        Error.Validation(
            "Basket.GuestBuyerIdRequired",
            "Guest shoppers must send the X-Buyer-Id header with a client-generated identifier.");
    public static readonly Error AuthenticatedBuyerIdMissing =
        Error.Validation(
            "Basket.AuthenticatedBuyerIdMissing",
            "The user id claim is missing or invalid in the authentication token.");
    public static readonly Error InvalidBuyerId =
        Error.Validation(
            "Basket.InvalidBuyerId",
            "A valid buyer id is required.");
    public static readonly Error InvalidProductId =
        Error.Validation(
            "Basket.InvalidProductId",
            "Product id is required.");
    public static readonly Error InvalidProductName =
        Error.Validation(
            "Basket.InvalidProductName",
            "Product name is required.");
    public static readonly Error ProductNameTooLong =
        Error.Validation(
            "Basket.ProductNameTooLong",
            "Product name exceeds the maximum allowed length.");
    public static readonly Error InvalidPictureUrl =
        Error.Validation(
            "Basket.InvalidPictureUrl",
            "Picture url is required.");
   
    public static readonly Error InvalidQuantity =
        Error.Validation(
            "Basket.InvalidQuantity",
            $"Quantity must be between {BasketItem.MinQuantity} and {BasketItem.MaxQuantity}.");
    public static readonly Error InvalidQuantityIncrement =
        Error.Validation(
            "Basket.InvalidQuantityIncrement",
            $"Quantity increment is invalid. The resulting quantity must stay between {BasketItem.MinQuantity} and {BasketItem.MaxQuantity}.");    
    public static readonly Error QuantityExceedsMax =
        Error.Validation(
            "Basket.QuantityExceedsMax",
            $"Quantity exceeds the maximum allowed value of {BasketItem.MaxQuantity}.");
    public static readonly Error InvalidUnitPrice =
        Error.Validation(
            "Basket.InvalidUnitPrice",
            "Unit price must be greater than zero.");
    public static readonly Error UnitPriceTooHigh =
        Error.Validation(
            "Basket.UnitPriceTooHigh",
            "Unit price exceeds the maximum allowed value.");
    public static readonly Error BasketEmpty =
        Error.Validation(
            "Basket.Empty",
            "Basket has no items.");
    public static readonly Error UnAuthorized =
        Error.UnAuthorized(
            "Basket.UnAuthorized",
            "You must be signed in to modify the basket.");
    public static readonly Error Forbidden =
        Error.Forbidden(
            "Basket.Forbidden",
            "You are not allowed to access this basket.");
    public static readonly Error BasketNotFound =
        Error.NotFound(
            "Basket.NotFound",
            "Basket was not found.");
    public static readonly Error ItemNotFound =
        Error.NotFound(
            "Basket.ItemNotFound",
            "Basket item was not found.");
    public static readonly Error ProductNotFound =
        Error.NotFound(
            "Basket.ProductNotFound",
            "Product was not found.");
    public static readonly Error ItemAlreadyExists =
        Error.Conflict(
            "Basket.ItemAlreadyExists",
            "Basket already contains this product.");
    public static readonly Error ProductUnavailable =
        Error.Conflict(
            "Basket.ProductUnavailable",
            "Product is no longer available.");
    public static readonly Error InsufficientStock =
        Error.Conflict(
            "Basket.InsufficientStock",
            "Not enough stock for the requested quantity.");
    public static readonly Error PriceMismatch =
        Error.Conflict(
            "Basket.PriceMismatch",
            "Product price has changed. Refresh the basket and try again.");
    public static readonly Error BasketExpired =
        Error.Conflict(
            "Basket.Expired",
            "Basket has expired. Create a new basket.");
    public static readonly Error ConcurrentUpdate =
        Error.Conflict(
            "Basket.ConcurrentUpdate",
            "Basket was modified by another request. Retry the operation.");
    public static readonly Error BuyerMismatch =
        Error.Conflict(
            "Basket.BuyerMismatch",
            "This basket belongs to a different buyer.");
    public static readonly Error CannotMergeGuestBasket =
        Error.Conflict(
            "Basket.CannotMergeGuestBasket",
            "Guest basket cannot be merged into the authenticated basket.");
    public static readonly Error CannotCheckoutEmptyBasket =
        Error.Conflict(
            "Basket.CannotCheckoutEmptyBasket",
            "Cannot checkout because the basket has no items.");
    public static readonly Error TotalPriceOverflow =
        Error.Failure(
            "Basket.TotalPriceOverflow",
            "Total price overflow for the given unit price and quantity.");
    public static readonly Error AnonymousBuyerRequird =
        Error.Failure(
            "Basket.AnonymousBuyerRequerd",
            "Anonymous Buyer Requerd");
}
