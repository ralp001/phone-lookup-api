using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PhoneLookup.Domain.Entities;

namespace PhoneLookup.Infrastructure.Persistence.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.CountryCode)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.CountryIso)
            .IsRequired()
            .HasMaxLength(10);

        builder.HasMany(c => c.CountryDetails)
            .WithOne(cd => cd.Country)
            .HasForeignKey(cd => cd.CountryId);
    }
}