using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Application.Messaging;
using Store.Application.Products.Dtos;
using Store.Application.Products.Qureies;

namespace Store.Api.Controllers
{
    public class ProductsController
        (ISender sender) : ApiControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<GetAllProductsResponse>>>> GetAll([FromQuery] GetPagedProductsQuery query, CancellationToken ct = default)
        {
            var products = await sender.Send(query, ct);
            return FromPagedResult(products, query.PageNumber, query.PageSize, "Products retrieved successfully.");
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<GetByIdProductResponse>>> GetbyId(Guid id, CancellationToken ct = default)
        {
            var product = await sender.Send(new GetByIdProductQuery(id), ct);
            return FromResult(product);

        }

    }
}
