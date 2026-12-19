using AeroVault.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AeroVault.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditController(IAuditRepository auditRepository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetRecentLogs(CancellationToken ct)
    {
        var logs = await auditRepository.GetRecentLogsAsync(ct: ct);
        return Ok(logs);
    }
}