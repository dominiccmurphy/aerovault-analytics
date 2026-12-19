using AeroVault.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/airspace/[controller]")]
public class Countries(ICountryRepository countryRepository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateTime? date, CancellationToken ct)
    {
        var records = await countryRepository.GetCountryInfoBySnapshotDateAsync(date, ct);
        return records is null ? NotFound() : Ok(records);
    }
}