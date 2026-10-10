using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Application.Messaging;
using Store.Application.Products.Dtos;
using Store.Application.Types.Dtos;
using Store.Application.Types.Quries;

namespace Store.Api.Controllers;

public class TypesController(ISender sender) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponce<IReadOnlyList<GetAllTypesResponce>>>> GetAll(CancellationToken ct = default)
    {
        var types = await sender.Send(new GetAllTypesQuery(), ct);
        return FromResult(types);
    }
}
