using Store.Domain.Common;
using Store.Domain.Common.Errors;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json.Serialization;

namespace Store.Domain.Entities;

public class BasketItem
{
    public const int MaxQuantity = 100;
    public const int MinQuantity = 1;
   
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public string PictureUrl { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    [JsonConstructor]
    private BasketItem(Guid productId, string productName, string pictureUrl, int quantity, decimal unitPrice)
    {
        ProductId = productId;
        ProductName = productName;
        PictureUrl = pictureUrl;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public static Result<BasketItem> Create(Guid productId, string productName, string pictureUrl, int quantity, decimal unitPrice)
    {
        if(productId == Guid.Empty)
            return Result<BasketItem>.Failure(BasketError.InvalidProductId);
        
        if(string.IsNullOrEmpty(productName))
            return Result<BasketItem>.Failure(BasketError.InvalidProductName);
        
        if(string.IsNullOrEmpty(pictureUrl))
            return Result<BasketItem>.Failure(BasketError.InvalidPictureUrl);
        
        if(quantity is < MinQuantity or > MaxQuantity)
            return Result<BasketItem>.Failure(BasketError.InvalidQuantity);
        
        if(unitPrice <= 0)
            return Result<BasketItem>.Failure(BasketError.InvalidUnitPrice);

        var basketItem = new BasketItem(productId, productName, pictureUrl, quantity, unitPrice);
        return Result<BasketItem>.Success(basketItem);
    }

    public decimal LineTotal => UnitPrice * Quantity;


   public Result IncreaseQuantity(int amount)
   {
        if (amount < 0)
            return Result.Failure(BasketError.InvalidQuantityIncrement);
        var newQuantity = Quantity + amount;

        if (newQuantity> MaxQuantity)
            return Result.Failure(BasketError.QuantityExceedsMax);

        Quantity = newQuantity;
        return Result.Success();
   }

    public Result SetQuantity(int amount)
    {
        if (amount is < MinQuantity or > MaxQuantity)
            return Result.Failure(BasketError.InvalidQuantity);
        Quantity = amount;
        return Result.Success();
    }

    public Result SetUnitPrice(decimal unitPrice)
    {
        if (unitPrice <= 0)
            return Result.Failure(BasketError.InvalidUnitPrice);
        UnitPrice = unitPrice;
        return Result.Success();
    }

}
