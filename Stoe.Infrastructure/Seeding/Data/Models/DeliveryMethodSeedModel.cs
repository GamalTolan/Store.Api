using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Infrastructure.Seeding.Data.Models;

public class DeliveryMethodSeedModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get;  set; }
    public string EstimatedDeliveryTime { get; set; } = null!;
    public bool IsAvailable { get; set; }
    public int DisplayOrder { get; set; }
}
