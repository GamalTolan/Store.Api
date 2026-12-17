using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Application.Identity.Commands;
using Store.Application.Identity.Dtos;
using Store.Application.Identity.Queries;
using Store.Application.Messaging;

namespace Store.Api.Controllers;

[Authorize]
public class UserController(ISender sender) : ApiControllerBase
{
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<UserProfileResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserProfileResponse>>> GetCurrentUser(
        CancellationToken ct)
    {
        var result = await sender.Send(new GetCurrentUserQuery(), ct);
        return FromResult(result);
    }

    [HttpPut("me")]
    [ProducesResponseType(typeof(ApiResponse<UserProfileResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<UserProfileResponse>>> UpdateProfile(
        [FromBody] UpdateProfileRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(new UpdateProfileCommand(request.DisplayName), ct);
        return FromResult(result, "Profile updated successfully");
    }

    [HttpGet("me/addresses")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<UserAddressResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UserAddressResponse>>>> GetAddresses(
        CancellationToken ct)
    {
        var result = await sender.Send(new GetUserAddressesQuery(), ct);
        return FromResult(result);
    }

    [HttpPost("me/addresses")]
    [ProducesResponseType(typeof(ApiResponse<UserAddressResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<UserAddressResponse>>> AddAddress(
        [FromBody] AddUserAddressRequest request,
        CancellationToken ct)
    {
        var command = new AddUserAddressCommand(
            request.RecipientFirstName,
            request.RecipientLastName,
            request.PhoneNumber,
            request.Country,
            request.City,
            request.Street,
            request.IsDefaultShipping);

        var result = await sender.Send(command, ct);
        if (result.IsFailure)
            return Problem(result);

        var body = ApiResponse<UserAddressResponse>.Ok(
            result.Value,
            HttpContext.TraceIdentifier,
            "Address added successfully");

        return StatusCode(StatusCodes.Status201Created, body);
    }
}