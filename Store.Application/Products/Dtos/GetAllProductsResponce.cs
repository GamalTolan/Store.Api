namespace Store.Application.Products.Dtos;

public record GetAllProductsResponce
    (Guid Id,
    string Name,
    string Description,
    decimal Price,
    string BrndName,
    string TypeName,
    string PictureUrl)
{
}
