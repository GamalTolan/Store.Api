using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Application.Products.Dtos;
using Store.Application.Types.Dtos;
using Store.Application.Types.Quries;

namespace Store.Api.Controllers
{
    public class TypesController(GetAllTypesQuery getAllTypes) : ApiControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponce<IReadOnlyList<GetAllTypesResponse>>>> GetAll(CancellationToken ct = default)
        {
            var types = await getAllTypes.ExecuteAsync(ct);
            return FromResult(types);
        }
    }
}
