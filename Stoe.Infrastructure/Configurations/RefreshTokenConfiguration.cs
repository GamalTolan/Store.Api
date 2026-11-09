using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Entities;

namespace Store.Infrastructure.Configurations;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.HashedToken)
            .HasMaxLength(RefreshToken.MaxTokenHashLength)
            .IsRequired();

        builder.Property(x => x.Expiration)
            .IsRequired();

        builder.Property(x => x.ReplacedByHashedToken)
            .HasMaxLength(RefreshToken.MaxTokenHashLength);

        builder.Property(x => x.IsDeleted)
            .HasDefaultValue(false);

        builder.HasIndex(x => x.HashedToken)
            .IsUnique();

        builder.HasIndex(x => x.UserId);
    }
}
