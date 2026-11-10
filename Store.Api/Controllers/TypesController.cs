using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Application.Messaging;
using Store.Application.Products.Dtos;
using Store.Application.Types.Dtos;
using Store.Application.Types.Queries;

namespace Store.Api.Controllers;

public class TypesController(ISender sender) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<GetAllTypesResponse>>>> GetAll(CancellationToken ct = default)
    {
        var types = await sender.Send(new GetAllTypesQuery(), ct);
        return FromResult(types);
    }
}
