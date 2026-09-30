using Microsoft.AspNetCore.Mvc;
using Store.Application.Products.Dtos;
using Store.Application.Products.Quries;

namespace Store.Api.Controllers
{
    public class ProductsController
        (GetAllProductsQuery getAllProducts, GetByIdProductQuery getByIdProduct) : ApiControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<GetAllProductsResponce>>> GetAll(CancellationToken ct = default)
        {
            var products = await getAllProducts.ExecuteAsync(ct);
            return Ok(products.Value);
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<GetByIdProductsResponce>> GetbyId(Guid id, CancellationToken ct = default)
        {
            var product = await getByIdProduct.ExecuteAsync(id, ct);
            return product.Match<ActionResult<GetByIdProductsResponce>>
                (p => Ok(p), error => NotFound(error.ErrorMessage));

        }

    }
}
