using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Application.Messaging;
using Store.Application.Orders.Commands;
using System.Text;

namespace Store.Api.Controllers;

public class PaymentController(ISender sender) : ApiControllerBase
{
    [AllowAnonymous]
    [HttpPost("webhook")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Webhook(CancellationToken ct)
    {
        
        using var reader = new StreamReader(Request.Body, Encoding.UTF8);
        var payload = await reader.ReadToEndAsync(ct);

        var signature = Request.Headers["Stripe-Signature"].ToString();

        var result = await sender.Send(new HandleStripeWebhookCommand(payload, signature), ct);

        return result.IsFailure ? Problem(result) : Ok();
    }
}
