using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Entities;

namespace Store.Infrastructure.Configurations;

public class DeliveryMethodConfiguration : IEntityTypeConfiguration<DeliveryMethod>
{
    public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
    {
        builder.ToTable("DeliveryMethods");
        builder.Property(x => x.Name).IsRequired().HasMaxLength(DeliveryMethod.MaxNameLength);
        builder.Property(x => x.Description).HasMaxLength(DeliveryMethod.MaxDescriptionLength);

        builder.Property(x => x.EstimatedDeliveryTime)
            .IsRequired()
            .HasMaxLength(DeliveryMethod.MaxDeliveryTimeLength);

        builder.Property(x => x.Price).HasPrecision(18, 2);
        builder.HasIndex(x => x.Name);

        builder.HasQueryFilter(x => x.IsDeleted == false);
    }
}
