using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Application.DeliveryMethods.Commands;
using Store.Application.DeliveryMethods.Dtos;
using Store.Application.DeliveryMethods.Queries;
using Store.Application.Messaging;

namespace Store.Api.Controllers;


public class DeliveryMethodController(ISender sender) : ApiControllerBase
{
    

    [HttpGet("getAll")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<DeliveryMethodResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DeliveryMethodResponse>>>> GetAll(
        CancellationToken ct)
    {
        var result = await sender.Send(new GetDeliveryMethodsQuery(), ct);
        return FromResult(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<DeliveryMethodResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<DeliveryMethodResponse>>> GetById(
        Guid id,
        CancellationToken ct)
    {
        var result = await sender.Send(new GetDeliveryMethodByIdQuery(id), ct);
        return FromResult(result);
    }

    [HttpPost("create")]
    [ProducesResponseType(typeof(ApiResponse<DeliveryMethodResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<DeliveryMethodResponse>>> Create(
        [FromBody] CreateDeliveryMethodRequest request,
        CancellationToken ct)
    {
        var command = new CreateDeliveryMethodCommand(
            request.Name,
            request.Price,
            request.EstimatedDeliveryTime,
            request.Description,
            request.IsAvailable,
            request.DisplayOrder);

        var result = await sender.Send(command, ct);
        if (result.IsFailure)
            return Problem(result);

        var body = ApiResponse<DeliveryMethodResponse>.Ok(
            result.Value,
            HttpContext.TraceIdentifier,
            "Delivery method created successfully");

        return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, body);
    }

    [HttpPut("update/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<DeliveryMethodResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<DeliveryMethodResponse>>> Update(
        Guid id,
        [FromBody] UpdateDeliveryMethodRequest request,
        CancellationToken ct)
    {
        var command = new UpdateDeliveryMethodCommand(
            id,
            request.Name,
            request.Price,
            request.EstimatedDeliveryTime,
            request.Description,
            request.IsAvailable,
            request.DisplayOrder);

        var result = await sender.Send(command, ct);
        return FromResult(result, "Delivery method updated successfully");
    }

    [HttpDelete("delete/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        var result = await sender.Send(new DeleteDeliveryMethodCommand(id), ct);
        return FromResult(result, "Delivery method deleted successfully");
    }
}