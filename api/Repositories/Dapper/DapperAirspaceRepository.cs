using Dapper;
using Npgsql;
using AeroVault.API.Repositories.Interfaces;

namespace AeroVault.API.Repositories.Dapper;

public class DapperAirspaceRepository(NpgsqlDataSource dataSource) : IAirspaceRepository
{
    public async Task<IEnumerable<AirlineSnapshotDto>> GetAirlineSnapshotsAsync(DateTime? date, CancellationToken ct = default)
    {
        await using var conn = await dataSource.OpenConnectionAsync(ct);
        var cmd = new CommandDefinition(
            @"SELECT *
              FROM vw_airline_snapshots
              WHERE snapshot_date = COALESCE(@Date::date, (SELECT MAX(snapshot_date) FROM vw_airline_snapshots))
              ORDER BY active_aircraft_count DESC;",
            new { Date = date },
            cancellationToken: ct
        );
        return await conn.QueryAsync<AirlineSnapshotDto>(cmd);
    }

    public async Task<AirlineSnapshotDto?> GetLatestAirlineSnapshotAsync(string icaoCode, CancellationToken ct = default)
    {
        await using var conn = await dataSource.OpenConnectionAsync(ct);
        var cmd = new CommandDefinition(
            @"SELECT *
              FROM vw_airline_snapshots
              WHERE LOWER(icao_code) = LOWER(@IcaoCode::text)
              ORDER BY snapshot_date DESC
              LIMIT 1;",
            new { IcaoCode = icaoCode },
            cancellationToken: ct
        );
        return await conn.QueryFirstOrDefaultAsync<AirlineSnapshotDto>(cmd);
    }

    public async Task<IEnumerable<CountrySnapshotDto>> GetCountrySnapshotsAsync(DateTime? date, CancellationToken ct = default)
    {
        await using var conn = await dataSource.OpenConnectionAsync(ct);
        var cmd = new CommandDefinition(
            @"SELECT *
              FROM vw_country_snapshots
              WHERE snapshot_date = COALESCE(@Date::date, (SELECT MAX(snapshot_date) FROM vw_country_snapshots))
              ORDER BY active_aircraft_count DESC;",
            new { Date = date },
            cancellationToken: ct
        );
        return await conn.QueryAsync<CountrySnapshotDto>(cmd);
    }
}