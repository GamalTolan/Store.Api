using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Entities;

namespace Store.Infrastructure.Configurations;

public class UserAddressConfiguration : IEntityTypeConfiguration<UserAddress>
{
    public void Configure(EntityTypeBuilder<UserAddress> builder)
    {
        builder.ToTable("UserAddresses");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.UserId)
            .IsRequired();

        builder.Property(a => a.RecipientFirstName)
            .IsRequired()
            .HasMaxLength(UserAddress.MaxNameLength);

        builder.Property(a => a.RecipientLastName)
            .IsRequired()
            .HasMaxLength(UserAddress.MaxNameLength);

        builder.Property(a => a.PhoneNumber)
            .IsRequired()
            .HasMaxLength(UserAddress.MaxPhoneLength);

        builder.Property(a => a.Country)
            .IsRequired()
            .HasMaxLength(UserAddress.MaxCountryLength);

        builder.Property(a => a.City)
            .IsRequired()
            .HasMaxLength(UserAddress.MaxCityLength);

        builder.Property(a => a.Street)
            .IsRequired()
            .HasMaxLength(UserAddress.MaxStreetLength);

        builder.Property(a => a.IsDefaultShipping)
            .IsRequired()
            .HasDefaultValue(false);
        builder.HasQueryFilter(a => a.IsDeleted == false);
        builder.HasIndex(a => a.UserId);
    }
}
