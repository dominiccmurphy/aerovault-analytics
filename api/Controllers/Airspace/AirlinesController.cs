using AeroVault.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/airspace/[controller]")]
public class Airlines(IAirlineRepository airlineRepository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateTime? date, CancellationToken ct)
    {
        var records = await airlineRepository.GetAirlinesBySnapshotDateAsync(date, ct);
        return Ok(records);
    }

    [HttpGet("{icaoCode}")]
    public async Task<IActionResult> Get(string icaoCode, CancellationToken ct)
    {
        var records = await airlineRepository.GetAirlineByIcaoCodeAsync(icaoCode, ct);
        return records is null ? NotFound() : Ok(records);
    }
}