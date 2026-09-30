using Microsoft.AspNetCore.Mvc;
using Store.Application.Brands.Dtos;
using Store.Application.Brands.Queries;
using Store.Application.Types.Dtos;
using Store.Infrastructure.Queries;

namespace Store.Api.Controllers
{
    public class BrandsController(GetAllBrandsQuery getAllBrands) : ApiControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<GetAllBrandsResponse>>> GetAll(CancellationToken ct = default)
        {
            var brands = await getAllBrands.ExecuteAsync(ct);
            return Ok(brands.Value);
        }
    }
}
