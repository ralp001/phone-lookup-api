using PhoneLookup.Domain.Common;

namespace PhoneLookup.Domain.Entities;

public class CountryDetail : BaseEntity
{
    public Guid CountryId { get; set; }

    public string Operator { get; set; } = default!;
    public string OperatorCode { get; set; } = default!;

    public Country Country { get; set; } = default!;
}