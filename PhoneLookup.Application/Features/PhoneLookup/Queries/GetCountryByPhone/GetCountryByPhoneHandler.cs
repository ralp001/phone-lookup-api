using MediatR;
using Microsoft.EntityFrameworkCore;
using PhoneLookup.Application.Common.Interfaces;
using PhoneLookup.Application.Features.PhoneLookup.DTOs;

namespace PhoneLookup.Application.Features.PhoneLookup.Queries.GetCountryByPhone;

public class GetCountryByPhoneHandler
    : IRequestHandler<GetCountryByPhoneQuery, PhoneResponseDto>
{
    private readonly IAppDbContext _context;

    public GetCountryByPhoneHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<PhoneResponseDto> Handle(
        GetCountryByPhoneQuery request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.PhoneNumber))
            throw new ArgumentException("Phone number is required");

        var countries = await _context.Countries
            .Include(c => c.CountryDetails)
            .ToListAsync(cancellationToken);

        var country = countries
            .OrderByDescending(c => c.CountryCode.Length)
            .FirstOrDefault(c => request.PhoneNumber.StartsWith(c.CountryCode));

        if (country == null)
            throw new KeyNotFoundException("Country not found");

        return new PhoneResponseDto
        {
            Number = request.PhoneNumber,
            Country = new CountryDto
            {
                CountryCode = country.CountryCode,
                Name = country.Name,
                CountryIso = country.CountryIso,
                CountryDetails = country.CountryDetails
                    .Select(cd => new CountryDetailDto
                    {
                        Operator = cd.Operator,
                        OperatorCode = cd.OperatorCode
                    }).ToList()
            }
        };
    }
}