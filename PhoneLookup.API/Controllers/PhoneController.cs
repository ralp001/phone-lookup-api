using MediatR;
using Microsoft.AspNetCore.Mvc;
using PhoneLookup.Application.Features.PhoneLookup.Queries.GetCountryByPhone;

[ApiController]
[Route("api/v1/phone")]
public class PhoneController : ControllerBase
{
    private readonly IMediator _mediator;

    public PhoneController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Detects country and telecom operators from a phone number
    /// </summary>
    /// <param name="phoneNumber">Phone number including country code</param>
    /// <returns>Country and operator details</returns>
    [HttpGet("lookup")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Lookup([FromQuery] string phoneNumber)
    {
        var result = await _mediator.Send(
            new GetCountryByPhoneQuery(phoneNumber));

        return Ok(result);
    }
}