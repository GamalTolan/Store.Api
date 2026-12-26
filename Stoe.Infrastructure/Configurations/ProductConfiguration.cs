using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Entities;

namespace Store.Infrastructure.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Description).IsRequired().HasMaxLength(700);
        builder.Property(p => p.PictureUrl).IsRequired().HasMaxLength(500);
        builder.Property(x => x.UpdatedAt).IsRequired(false);
        builder.Property(p => p.Price).HasPrecision(18, 2);

        builder.HasOne(p => p.Brand)
            .WithMany(b => b.Products)
            .HasForeignKey(p=>p.BrandId).OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(p => p.ProductType)
            .WithMany(t => t.Products)
            .HasForeignKey(p=>p.ProductTypeId).OnDelete(DeleteBehavior.NoAction); ;

        builder.HasQueryFilter(b => b.IsDeleted == false);

    }
}
