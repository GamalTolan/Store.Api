using Store.Domain.Entities;

namespace Store.Domain.Common.Errors;

public class ProductErrors
{
    public static readonly Error NameRequired =
        Error.Validation("Product.NameRequired", "Product name is required");
    public static readonly Error NameTooLong =
        Error.Validation("Product.NameTooLong", $"Product name cannot exceed {Product.NameMaxLength} characters");
    public static readonly Error DescriptionRequired =
        Error.Validation("Product.DescriptionRequired", "Product description is required");
    public static readonly Error DescriptionTooLong =
        Error.Validation("Product.DescriptionTooLong", $"Product description cannot exceed {Product.DescriptionMaxLength} characters");
    public static readonly Error PictureUrlRequired =
        Error.Validation("Product.PictureUrlRequired", "Product picture URL is required");
    public static readonly Error PictureUrlTooLong =
        Error.Validation("Product.PictureUrlTooLong", $"Product picture URL cannot exceed {Product.PictureMaxLength} characters");
    public static readonly Error PriceInvalid =
        Error.Validation("Product.PriceInvalid", "Product price must be greater than zero");
    public static readonly Error BrandRequired =
        Error.Validation("Product.BrandRequired", "Product brand is required");
    public static readonly Error ProductTypeRequired =
        Error.Validation("Product.ProductTypeRequired", "Product type is required");
    public static readonly Error NotFound =
        Error.NotFound("Product.NotFound", "Product is not found");
    public static readonly Error DuplicateName =
        Error.Conflict("Product.DuplicateName", "A product with this name already exists");
    public static readonly Error UnAuthorized =
        Error.UnAuthorized("Product.UnAuthorized", "You are not authorized to access this product");
    public static readonly Error Forbidden =
        Error.Forbidden("Product.Forbidden", "You are not allowed to modify this product");
    public static readonly Error Failure =
        Error.Failure("Product.Failure", "An unexpected error occurred while processing the product");

}
