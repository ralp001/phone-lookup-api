namespace PhoneLookup.Application.Features.PhoneLookup.DTOs;

public class PhoneResponseDto
{
    public string Number { get; set; } = default!;
    public CountryDto Country { get; set; } = default!;
}