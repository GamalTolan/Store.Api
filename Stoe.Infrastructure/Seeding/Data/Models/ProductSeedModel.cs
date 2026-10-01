using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Infrastructure.Seeding.Data.Models;

public class ProductSeedModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string PictureUrl { get; set; } = null!;
    public decimal Price { get; set; }
    public string BrandName { get; set; } = null!;
    public string TypeName { get; set; } = null!;
}
