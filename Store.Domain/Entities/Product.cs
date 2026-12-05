using Store.Domain.Common;
using Store.Domain.Common.Errors;
using System.Xml.Linq;

namespace Store.Domain.Entities;

public class Product : BaseEntity
{
    public const int NameMaxLength = 100;
    public const int DescriptionMaxLength = 1000;
    public const int PictureMaxLength = 500;
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public string PictureUrl { get; private set; } = null!;

    public decimal Price { get; private set; }
    public Guid BrandId { get; set; }
    public Brand Brand { get; private set; } = null!;
    public Guid ProductTypeId { get; set; }
    public ProductType ProductType { get; private set; } = null!;

    private Product() { }
    public static Result<Product> Create(
    string name,
    string description,
    string pictureUrl,
    decimal price,
    Guid brandId,
    Guid productTypeId)
    {
        var product = new Product();

        var result = product.SetName(name);
        if (result.IsFailure)
            return Result<Product>.Failure(result.Error!);
        result = product.SetDescription(description);
        if (result.IsFailure)
            return Result<Product>.Failure(result.Error!);
        result = product.SetPictureUrl(pictureUrl);
        if (result.IsFailure)
            return Result<Product>.Failure(result.Error!);
        result = product.ChangePrice(price);
        if (result.IsFailure)
            return Result<Product>.Failure(result.Error!);
        result = product.ChangeBrand(brandId);
        if (result.IsFailure)
            return Result<Product>.Failure(result.Error!);
        result = product.ChangeProductType(productTypeId);
        if (result.IsFailure)
            return Result<Product>.Failure(result.Error!);
        return Result<Product>.Success(product);
    }
    public Result Update(
    string name,
    string description,
    string pictureUrl,
    decimal price,
    Guid brandId,
    Guid productTypeId)
    {
        var result = SetName(name);
        if (result.IsFailure)
            return result;
        result = SetDescription(description);
        if (result.IsFailure)
            return result;
        result = SetPictureUrl(pictureUrl);
        if (result.IsFailure)
            return result;
        result = ChangePrice(price);
        if (result.IsFailure)
            return result;
        result = ChangeBrand(brandId);
        if (result.IsFailure)
            return result;
        return ChangeProductType(productTypeId);
    }

    private Result SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure(ProductErrors.NameRequired);
        if (name.Length > NameMaxLength)
            return Result.Failure(ProductErrors.NameTooLong);

        Name = name.Trim();
        return Result.Success();
    }
    private Result SetDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return Result.Failure(ProductErrors.DescriptionRequired);
        if (description.Length > DescriptionMaxLength)
            return Result.Failure(ProductErrors.DescriptionTooLong);
        Description = description.Trim();
        return Result.Success();
    }
    private Result SetPictureUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return Result.Failure(ProductErrors.PictureUrlRequired);
        if (url.Length > PictureMaxLength)
            return Result.Failure(ProductErrors.PictureUrlTooLong);
        PictureUrl = url.Trim();
        return Result.Success();
    }
    public Result ChangePrice(decimal price)
    {
        if (price <= 0)
            return Result.Failure(ProductErrors.PriceInvalid);
        Price = price;
        return Result.Success();
    }
    public Result ChangeBrand(Guid brandId)
    {
        if (brandId == Guid.Empty)
            return Result.Failure(ProductErrors.BrandRequired);
        BrandId = brandId;
        return Result.Success();
    }
    public Result ChangeProductType(Guid typeId)
    {
        if (typeId == Guid.Empty)
            return Result.Failure(ProductErrors.ProductTypeRequired);
        ProductTypeId = typeId;
        return Result.Success();
    }
}