using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Application.Products.Dtos;
using Store.Application.Products.Quries;

namespace Store.Api.Controllers
{
    public class ProductsController
        (GetAllProductsQuery getAllProducts, GetByIdProductQuery getByIdProduct) : ApiControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<ApiResponce<IReadOnlyList<GetAllProductsResponce>>>> GetAll(CancellationToken ct = default)
        {
            var products = await getAllProducts.ExecuteAsync(ct);
            return FromResult(products);
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponce<GetByIdProductsResponce>>> GetbyId(Guid id, CancellationToken ct = default)
        {
            var product = await getByIdProduct.ExecuteAsync(id, ct);
            return FromResult(product);

        }

    }
}
