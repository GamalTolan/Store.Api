using Store.Domain.Common;
using Store.Domain.Common.Errors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Store.Domain.Entities;

public class Basket
{
    public Guid BuyerId { get; set; }
    public List<BasketItem> Items { get; set; } = [];

    [JsonConstructor]
    private Basket(Guid buyerId, List<BasketItem> items)
    {
        BuyerId = buyerId;
        Items = items;
    }
 
    private Basket(Guid buyerId)
    {
        BuyerId = buyerId;
        Items = [];
    }

    public static Result<Basket> CreateEmpity(Guid buyerId)
    {
        if (buyerId == Guid.Empty)
            return Result<Basket>.Failure(BasketError.InvalidBuyerId);

        return Result<Basket>.Success(new Basket(buyerId));
    }
    public int TotalItems => Items.Sum(item => item.Quantity);
    public decimal SubTotal => Items.Sum(item => item.LineTotal);

    public Result AddItem(Guid productId , string productName , 
        string pictureUrl , decimal unitPrice, int quentity)
    {
        var existingItem = Items.FirstOrDefault(item => item.ProductId == productId);
        if (existingItem is not null)
            existingItem.IncreaseQuantity(quentity);

        var createResult = BasketItem.Create(productId, productName, pictureUrl, quentity, unitPrice);
        if (createResult.IsFailure)
            return Result.Failure(createResult.Error); 
        Items.Add(createResult.Value);
        return Result.Success();
    }

    public Result RemoveItem(Guid productId)
    {
        var item = Items.FirstOrDefault(item => item.ProductId == productId);
        if (item is null)
            return Result.Failure(BasketError.ItemNotFound);
        Items.Remove(item);
        return Result.Success();

    }

    public Result UpdateItemQuentity(Guid productId ,int quantity)
    {
        var item = Items.FirstOrDefault(item => item.ProductId == productId);
        if (item is null)
            return Result.Failure(BasketError.ItemNotFound);
        item.SetQuantity(quantity);
        return Result.Success();
    }
    public Result Clear()
    {
        Items.Clear();
        return Result.Success();
    }
    public Result Merge(Basket other)
    {
        if (other.BuyerId == BuyerId)
            return Result.Failure(BasketError.CannotMergeGuestBasket);
        foreach(var item in other.Items)
        {
            var mergedResult = AddItem(item.ProductId, item.ProductName, item.PictureUrl, item.UnitPrice, item.Quantity);
            if (mergedResult.IsFailure)
                return Result.Failure(mergedResult.Error);
        }
        return Result.Success();

    }

}
