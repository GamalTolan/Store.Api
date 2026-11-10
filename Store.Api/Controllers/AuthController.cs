using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Application.Identity.Commands;
using Store.Application.Identity.Dtos;
using Store.Application.Messaging;

namespace Store.Api.Controllers;

public class AuthController(ISender sender) : ApiControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<EmailSentResponse>>> Register(
        [FromBody] RegisterCommand command,
        CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return FromResult(result, result.IsSuccess ? result.Value.Message : null);
    }

    [HttpPost("confirm-email")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse>> ConfirmEmail(
        [FromBody] ConfirmEmailCommand command,
        CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return FromResult(result, result.IsSuccess ? "Email confirmed successfully." : null);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(
        [FromBody] LoginCommand command,
        CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return FromResult(result, "Logged in successfully.");
    }

    [HttpPost("refresh-token")]
    [AllowAnonymous] // the access token is usually expired at this point
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Refresh(
        [FromBody] RefreshTokenCommand command,
        CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return FromResult(result, "Token refreshed successfully.");
    }
    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse>> Logout(
    [FromBody] LogoutCommand command,
    CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return FromResult(result, "Logged out successfully.");


    }
}
