using Microsoft.EntityFrameworkCore;
using Store.Domain.Entities;
using Store.Infrastructure.DbContexts;
using Store.Infrastructure.Seeding.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Infrastructure.Seeding;

public class DeliveryMethodSeeder(StoreDbContext context) : IDataSeeder
{
    public int Order => 4;

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await context.DeliveryMethods.AnyAsync())
            return;
        
       await JsonSeeder.SeedEmpityAsync<DeliveryMethod, DeliveryMethodSeedModel>(context.DeliveryMethods, "DeliveryMethods.json", m =>
        {
            var result = DeliveryMethod.Create(m.Id,m.Name,m.Price,m.EstimatedDeliveryTime,m.DisplayOrder,m.Description,m.IsAvailable);
            if (result.IsFailure)
                throw new InvalidOperationException(result.Error.ErrorMessage);
            return result.Value;
        },ct);
    }
}
