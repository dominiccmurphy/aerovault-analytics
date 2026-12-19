using AeroVault.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AeroVault.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AircraftCommercialController(
    IAircraftRepository aircraftRepo,
    ILogger<AircraftCommercialController> logger) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAircraftCommercialDto dto, CancellationToken ct)
    {
        var fullModel = await aircraftRepo.CreateCommercialSpecsAsync(dto, ct);
        return fullModel is null ? NotFound() : Ok(fullModel);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAircraftCommercialDto dto, CancellationToken ct)
    {
        logger.LogInformation("PUT /api/aircraftcommercial/{Id}: {@Dto}", id, dto);
        var fullModel = await aircraftRepo.UpdateCommercialSpecsAsync(id, dto, ct);
        return fullModel is null ? NotFound() : Ok(fullModel);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        logger.LogInformation("DELETE /api/aircraftcommercial/{Id}", id);
        var deleted = await aircraftRepo.DeleteCommercialSpecsAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}