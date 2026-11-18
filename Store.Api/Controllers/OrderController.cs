using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Application.Messaging;
using Store.Application.Orders.Commands;
using Store.Application.Orders.Dtos;
using Store.Application.Orders.Queries;

namespace Store.Api.Controllers;

public class OrderController(ISender sender) : ApiControllerBase
{
    private const int MaxPageSize = 50;

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<OrderResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<OrderResponse>>>> GetMyOrders(
        [FromQuery] GetMyOrdersPagedQuery query,
        CancellationToken ct = default)
    {

        var result = await sender.Send(query, ct);
        return FromPagedResult(result, query.PageNumber, query.PageSize, "Orders retrieved successfully");
    }

    [HttpGet("getById/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> GetById(
        Guid id,
        CancellationToken ct)
    {
        var result = await sender.Send(new GetOrderByIdQuery(id), ct);
        return FromResult(result);
    }

    [HttpPost("create")]
    [ProducesResponseType(typeof(ApiResponse<OrderResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> Create(
        [FromBody] CreateOrderRequest request,
        CancellationToken ct)
    {
        var command = new CreateOrderCommand(request.DeliveryMethodId, request.ShippingAddressId);

        var result = await sender.Send(command, ct);
        if (result.IsFailure)
            return Problem(result);

        var body = ApiResponse<OrderResponse>.Ok(
            result.Value,
            HttpContext.TraceIdentifier,
            "Order created successfully");

        return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, body);
    }

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(typeof(ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> Cancel(
        Guid id,
        CancellationToken ct)
    {
        var result = await sender.Send(new CancelOrderCommand(id), ct);
        return FromResult(result, "Order cancelled successfully");
    }
}