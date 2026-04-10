using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PhoneLookup.Domain.Entities;

namespace PhoneLookup.Infrastructure.Persistence.Configurations;

public class CountryDetailConfiguration : IEntityTypeConfiguration<CountryDetail>
{
    public void Configure(EntityTypeBuilder<CountryDetail> builder)
    {
        builder.HasKey(cd => cd.Id);

        builder.Property(cd => cd.Operator)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(cd => cd.OperatorCode)
            .IsRequired()
            .HasMaxLength(50);
    }
}