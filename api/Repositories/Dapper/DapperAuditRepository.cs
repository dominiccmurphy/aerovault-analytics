using Dapper;
using Npgsql;
using AeroVault.API.Repositories.Interfaces;

namespace AeroVault.API.Repositories.Dapper;

public class DapperAuditRepository(NpgsqlDataSource dataSource) : IAuditRepository
{
    public async Task<IEnumerable<AuditLogDto>> GetRecentLogsAsync(int limit = 200, CancellationToken ct = default)
    {
        await using var conn = await dataSource.OpenConnectionAsync(ct);
        var cmd = new CommandDefinition(
            @"SELECT
                audit_id,
                table_name,
                record_key,
                action,
                old_values::text AS old_values,
                new_values::text AS new_values,
                changed_at
              FROM audit_logs
              ORDER BY changed_at DESC
              LIMIT @Limit;",
            new { Limit = limit },
            cancellationToken: ct
        );
        return await conn.QueryAsync<AuditLogDto>(cmd);
    }
}