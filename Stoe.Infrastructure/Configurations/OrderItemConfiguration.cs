using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Infrastructure.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");
        builder.HasKey(x => x.Id);
        
        builder.OwnsOne(x => x.ItemOrdered, p =>
        {
            p.Property(p => p.ProductId).IsRequired();
            p.Property(x => x.ProductName).IsRequired().HasMaxLength(ProductItemOrdered.MaxProductNameLength);
            p.Property(x => x.PictureUrl).IsRequired().HasMaxLength(ProductItemOrdered.MaxPictureUrlLength);
            p.Property(x => x.UnitPrice).HasPrecision(18, 2);
            p.HasIndex(x=>x.ProductId);
        });

        builder.Navigation(x => x.ItemOrdered).IsRequired();

        builder.HasIndex(x => x.OrderId);

        builder.Ignore(x => x.LineTotal);

    }
}
