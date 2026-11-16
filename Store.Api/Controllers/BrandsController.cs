using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Application.Brands.Dtos;
using Store.Application.Brands.Queries;
using Store.Application.DeliveryMethods.Dtos;
using Store.Application.DeliveryMethods.Queries;
using Store.Application.Messaging;

namespace Store.Api.Controllers
{
    public class BrandsController(ISender sender) : ApiControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<GetAllBrandsResponse>>>> GetAll(CancellationToken ct = default)
        {
            var brands = await sender.Send(new GetAllBrandsQuery(), ct);
            return FromResult(brands);
        }
        
    }
}
