namespace AeroVault.API.Repositories.Interfaces;

public interface IAuditRepository
{
    Task<IEnumerable<AuditLogDto>> GetRecentLogsAsync(int limit = 200, CancellationToken ct = default);
}