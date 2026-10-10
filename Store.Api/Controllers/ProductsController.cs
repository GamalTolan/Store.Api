using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Application.Messaging;
using Store.Application.Products.Dtos;
using Store.Application.Products.Quries;

namespace Store.Api.Controllers
{
    public class ProductsController
        (ISender sender) : ApiControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<ApiResponce<IReadOnlyList<GetAllProductsResponce>>>> GetAll(CancellationToken ct = default)
        {
            var products = await sender.Send(new GetAllProductsQuery(), ct);
            return FromResult(products);
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponce<GetByIdProductResponce>>> GetbyId(Guid id, CancellationToken ct = default)
        {
            var product = await sender.Send(new GetByIdProductQuery(id), ct);
            return FromResult(product);

        }

    }
}
