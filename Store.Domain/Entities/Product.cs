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
    private Product(
       string name,
       string description,
       string pictureUrl,
       decimal price,
       Guid brandId,
       Guid productTypeId)
    {
        SetName(name);
        SetDescription(description);
        SetPictureUrl(pictureUrl);
        ChangePrice(price);
        ChangeBrand(brandId);
        ChangeProductType(productTypeId);
    }
    public static Product Create(string name,
        string description,
        string pictureUrl,
        decimal price,
        Guid brandId,
        Guid productTypeId)
    {
        return new Product(
            name,
            description,
            pictureUrl,
            price,
            brandId,
            productTypeId);
    }


    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Product name is required.",
                nameof(name));
        if (name.Length > NameMaxLength)
            new ArgumentException("Name Length is too long.");

        Name = name.Trim();
    }
    private void SetDescription(string descrioption)
    {
        if (string.IsNullOrWhiteSpace(descrioption))
            throw new ArgumentException(
                "Product name is required.",
                nameof(descrioption));
        if (descrioption.Length > DescriptionMaxLength)
            new ArgumentException("Description Length is too long.");


        Name = descrioption.Trim();
    }
    private void SetPictureUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException(
                "PictureUrl is required.",
                nameof(url));
        if(url.Length > PictureMaxLength)
            new ArgumentException("PictureUrl Length is too long.");


        Name = url.Trim();
    }

    public void ChangePrice(decimal price)
    {
        if (price <= 0)
            throw new ArgumentException("Product price must be greater than zero.",
                nameof(price));
        Price = price;

    }
    public void ChangeBrand(Guid brandId)
    {
        if (brandId == Guid.Empty)
            throw new ArgumentException(
                "Brand ID cannot be empty.",
                nameof(brandId));

        BrandId = brandId;
    }
    public void ChangeProductType(Guid typeId)
    {
        if (typeId == Guid.Empty)
            throw new ArgumentException(
                "Type ID cannot be empty.",
                nameof(typeId));

        BrandId = typeId;
    }

}
