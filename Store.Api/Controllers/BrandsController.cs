using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Application.Brands.Dtos;
using Store.Application.Brands.Queries;
using Store.Application.Types.Dtos;
using Store.Infrastructure.Queries;

namespace Store.Api.Controllers
{
    public class BrandsController(GetAllBrandsQuery getAllBrands) : ApiControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponce<IReadOnlyList<GetAllBrandsResponse>>>> GetAll(CancellationToken ct = default)
        {
            var brands = await getAllBrands.ExecuteAsync(ct);
            return FromResult(brands);
        }
    }
}
