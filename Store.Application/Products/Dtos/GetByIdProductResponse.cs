namespace Store.Application.Products.Dtos;

public record GetByIdProductResponse(Guid Id,
    string Name,
    string Description,
    decimal Price,
    string BrndName,
    string TypeName,
    string PictureUrl)
{
}
