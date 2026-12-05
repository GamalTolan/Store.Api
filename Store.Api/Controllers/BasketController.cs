using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Application.Basket.Commands;
using Store.Application.Messaging;
using Store.Application.Basket.Dtos;
using Store.Domain.Common;
using Store.Domain.Repositories;
using System.Security.Claims;
using Store.Domain.Common.Errors;

namespace Store.Api.Controllers;

public class BasketController(ISender sender) : ApiControllerBase
{
    private const string AnonymousIdHeader = "X-Buyer-Id";

    // GET api/basket
    [HttpGet]
    public async Task<ActionResult<ApiResponse<GetBasketResponse>>> Get(
        [FromServices] IBasketStore basketStore,
        CancellationToken ct)
    {
        if (!TryGetBuyerId(out var buyerId))
            return BuyerIdMissing();

        var basket = await basketStore.GetOrCreateAsync(buyerId, ct);

        return Success(
            GetBasketResponse.From(basket),
            "Basket retrieved successfully");
    }

    // POST api/basket/items
    [HttpPost("items")]
    public async Task<ActionResult<ApiResponse<GetBasketResponse>>> AddItem(
        [FromBody] AddItemRequest request,
        CancellationToken ct)
    {
        if (!TryGetBuyerId(out var buyerId))
            return BuyerIdMissing();

        var command = new AddBasketItemCommand(
            buyerId,
            request.ProductId,
            request.Quantity);

        var result = await sender.Send(command, ct);

        return FromResult(result, "Item added to basket");
    }

    // PUT api/basket/items/{productId}
    [HttpPut("items/{productId:guid}")]
    public async Task<ActionResult<ApiResponse<GetBasketResponse>>> UpdateQuantity(
        Guid productId,
        [FromBody] UpdateQuantityRequest request,
        CancellationToken ct)
    {
        if (!TryGetBuyerId(out var buyerId))
            return BuyerIdMissing();

        var command = new UpdateBasketItemQuantityCommand(
            buyerId,
            productId,
            request.Quantity);

        var result = await sender.Send(command, ct);

        return FromResult(result, "Item quantity updated");
    }

    // DELETE api/basket/items/{productId}
    [HttpDelete("items/{productId:guid}")]
    public async Task<ActionResult<ApiResponse<GetBasketResponse>>> RemoveItem(
        Guid productId,
        CancellationToken ct)
    {
        if (!TryGetBuyerId(out var buyerId))
            return BuyerIdMissing();

        var command = new RemoveBasketItemeCommand(
            buyerId,
            productId);

        var result = await sender.Send(command, ct);

        return FromResult(result, "Item removed from basket");
    }

    // DELETE api/basket
    [HttpDelete]
    public async Task<ActionResult<ApiResponse<GetBasketResponse>>> Clear(
        CancellationToken ct)
    {
        if (!TryGetBuyerId(out var buyerId))
            return BuyerIdMissing();

        var command = new ClearBasketCommand(buyerId);

        var result = await sender.Send(command, ct);

        return FromResult(result, "Basket cleared");
    }

    // POST api/basket/merge
    [HttpPost("merge")]
    public async Task<ActionResult<ApiResponse<GetBasketResponse>>> Merge(
        CancellationToken ct)
    {
        var userId = GetAuthenticatedUserId();

        if (userId is null)
            return Problem(Result.Failure(BasketError.UnAuthorized));

        Guid anonymousId = Guid.Empty;

        if (Request.Headers.TryGetValue(AnonymousIdHeader, out var header))
            Guid.TryParse(header.ToString(), out anonymousId);

        var command = new MergeBasketCommand(
            userId.Value,
            anonymousId);

        var result = await sender.Send(command, ct);

        return FromResult(result, "Baskets merged successfully");
    }

    #region Helpers

    private bool TryGetBuyerId(out Guid buyerId)
    {
        var userId = GetAuthenticatedUserId();

        if (userId is not null)
        {
            buyerId = userId.Value;
            return true;
        }

        buyerId = Guid.Empty;

        return Request.Headers.TryGetValue(AnonymousIdHeader, out var header)
            && Guid.TryParse(header.ToString(), out buyerId)
            && buyerId != Guid.Empty;
    }

    private Guid? GetAuthenticatedUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(value, out var id) ? id : null;
    }

    private ActionResult BuyerIdMissing()
        => Problem(Result.Failure(
            Error.Validation(
                "Basket.BuyerIdRequired",
                $"Send a valid '{AnonymousIdHeader}' header or authenticate.")));

    #endregion
}

public record AddItemRequest(Guid ProductId, int Quantity);

public record UpdateQuantityRequest(int Quantity);
