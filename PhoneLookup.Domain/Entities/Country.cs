using PhoneLookup.Domain.Common;

namespace PhoneLookup.Domain.Entities;

public class Country : BaseEntity
{
    public string CountryCode { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string CountryIso { get; set; } = default!;

    public ICollection<CountryDetail> CountryDetails { get; set; } = new List<CountryDetail>();
}