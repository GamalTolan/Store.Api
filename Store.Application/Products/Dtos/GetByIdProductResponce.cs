namespace Store.Application.Products.Dtos;

public record GetByIdProductResponce(Guid Id,
    string Name,
    string Description,
    decimal Price,
    string BrndName,
    string TypeName,
    string PictureUrl)
{
}
