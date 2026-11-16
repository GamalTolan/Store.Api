using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Application.DeliveryMethods.Commands;
using Store.Application.DeliveryMethods.Dtos;
using Store.Application.DeliveryMethods.Queries;
using Store.Application.Messaging;

namespace Store.Api.Controllers
{
    public class DeliveryMethodController(ISender sender) : ApiControllerBase
    {
        [HttpGet("getAll")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<DeliveryMethodResponse>>>> GetAll(CancellationToken ct = default)
        {
            var deliveryMethods = await sender.Send(new GetDeliveryMethodsQuery(), ct);
            return FromResult(deliveryMethods);
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<DeliveryMethodResponse>>> GetbyId(Guid id, CancellationToken ct = default)
        {
            var product = await sender.Send(new GetDeliveryMethodByIdQuery(id), ct);
            return FromResult(product);

        }

        [HttpPost("create")]
        public async Task<ActionResult<ApiResponse<DeliveryMethodResponse>>> Create([FromBody] CreateDeliveryMethodCommand command, CancellationToken ct = default)
        {
            var result = await sender.Send(command, ct);
            return FromResult(result);

        }
        [HttpPut("update")]
        public async Task<ActionResult<ApiResponse<DeliveryMethodResponse>>> Update(Guid id, [FromBody] UpdateDeliveryMethodRequest request, CancellationToken ct = default)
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
            return FromResult(result, "Delivery method updated successfuly");
        }
        [HttpDelete("delete")]

        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct = default)
        {
            var result = await sender.Send(new DeleteDeliveryMethodCommand(id), ct);
            return FromResult(result, "Delivery method deleted successfuly");
        }
    }
}
public sealed record UpdateDeliveryMethodRequest(
    string Name,
    decimal Price,
    string EstimatedDeliveryTime,
    string? Description = null,
    bool IsAvailable = true,
    int DisplayOrder = 0);