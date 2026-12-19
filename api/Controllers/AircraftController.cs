using AeroVault.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AeroVault.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AircraftController(IAircraftRepository aircraftRepo) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? manufacturer, CancellationToken ct)
    {
        var records = await aircraftRepo.GetModelsAsync(manufacturer, ct);
        return Ok(records);
    }
}