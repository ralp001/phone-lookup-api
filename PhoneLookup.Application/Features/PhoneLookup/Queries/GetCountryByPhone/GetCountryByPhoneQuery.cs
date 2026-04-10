using MediatR;
using PhoneLookup.Application.Features.PhoneLookup.DTOs;

namespace PhoneLookup.Application.Features.PhoneLookup.Queries.GetCountryByPhone;

public class GetCountryByPhoneQuery : IRequest<PhoneResponseDto>
{
    public string PhoneNumber { get; set; } = default!;

    public GetCountryByPhoneQuery(string phoneNumber)
    {
        PhoneNumber = phoneNumber;
    }
}