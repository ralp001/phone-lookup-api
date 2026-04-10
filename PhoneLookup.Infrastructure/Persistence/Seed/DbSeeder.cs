using PhoneLookup.Domain.Entities;

namespace PhoneLookup.Infrastructure.Persistence.Seed;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Countries.Any()) return;

        var nigeriaId = Guid.NewGuid();
        var ghanaId = Guid.NewGuid();
        var beninId = Guid.NewGuid();
        var civId = Guid.NewGuid();

        var countries = new List<Country>
        {
            new Country { Id = nigeriaId, CountryCode = "234", Name = "Nigeria", CountryIso = "NG" },
            new Country { Id = ghanaId, CountryCode = "233", Name = "Ghana", CountryIso = "GH" },
            new Country { Id = beninId, CountryCode = "229", Name = "Benin Republic", CountryIso = "BN" },
            new Country { Id = civId, CountryCode = "225", Name = "Côte d'Ivoire", CountryIso = "CIV" }
        };

        var details = new List<CountryDetail>
        {
            new CountryDetail { Id = Guid.NewGuid(), CountryId = nigeriaId, Operator = "MTN Nigeria", OperatorCode = "MTN NG" },
            new CountryDetail { Id = Guid.NewGuid(), CountryId = nigeriaId, Operator = "Airtel Nigeria", OperatorCode = "ANG" },
            new CountryDetail { Id = Guid.NewGuid(), CountryId = nigeriaId, Operator = "9Mobile Nigeria", OperatorCode = "ETN" },
            new CountryDetail { Id = Guid.NewGuid(), CountryId = nigeriaId, Operator = "Globacom Nigeria", OperatorCode = "GLO NG" },

            new CountryDetail { Id = Guid.NewGuid(), CountryId = ghanaId, Operator = "Vodafone Ghana", OperatorCode = "Vodafone GH" },
            new CountryDetail { Id = Guid.NewGuid(), CountryId = ghanaId, Operator = "MTN Ghana", OperatorCode = "MTN Ghana" },
            new CountryDetail { Id = Guid.NewGuid(), CountryId = ghanaId, Operator = "Tigo Ghana", OperatorCode = "Tigo Ghana" },

            new CountryDetail { Id = Guid.NewGuid(), CountryId = beninId, Operator = "MTN Benin", OperatorCode = "MTN Benin" },
            new CountryDetail { Id = Guid.NewGuid(), CountryId = beninId, Operator = "Moov Benin", OperatorCode = "Moov Benin" },

            new CountryDetail { Id = Guid.NewGuid(), CountryId = civId, Operator = "MTN Côte d'Ivoire", OperatorCode = "MTN CIV" }
        };

        context.Countries.AddRange(countries);
        context.CountryDetails.AddRange(details);

        context.SaveChanges();
    }
}