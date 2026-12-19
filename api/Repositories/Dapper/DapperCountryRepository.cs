using Dapper;
using Npgsql;
using AeroVault.API.Repositories.Interfaces;

namespace AeroVault.API.Repositories.Dapper;

public class DapperCountryRepository(NpgsqlDataSource dataSource) : ICountryRepository
{
    public async Task<IEnumerable<CountrySnapshotDto>> GetCountryInfoBySnapshotDateAsync(DateTime? date, CancellationToken ct = default)
    {
        await using var conn = await dataSource.OpenConnectionAsync(ct);
        var cmd = new CommandDefinition(
            @"SELECT
                *
            FROM
                vw_country_snapshots
            WHERE
                snapshot_date = COALESCE(@Date::date, (SELECT MAX(snapshot_date) FROM vw_country_snapshots))
            ORDER BY
                active_aircraft_count DESC;",
            new { Date = date },
            cancellationToken: ct
        );
        return await conn.QueryAsync<CountrySnapshotDto>(cmd);
    }
}