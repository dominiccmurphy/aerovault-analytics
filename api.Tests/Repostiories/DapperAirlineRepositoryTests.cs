using AeroVault.API.Repositories.Dapper;
using AeroVault.API.Tests.Fixtures;
using Dapper;

namespace AeroVault.API.Tests.Repositories;

[Collection("PostgresCollection")]
public class DapperAirlineRepositoryTests(PostgresFixture fixture)
{
    [Fact]
    public async Task GetAirlineByIcaoCodeAsync_ReturnsLatestSnapshotCaseInsensitively()
    {
        var airlineRepo = new DapperAirlineRepository(fixture.DataSource);

        await using var conn = await fixture.DataSource.OpenConnectionAsync();
        await conn.ExecuteAsync(
            """
            INSERT INTO live_airline_snapshots (icao_code, snapshot_date, active_aircraft_count, avg_velocity_ms)
            SELECT 'BAW', '2026-12-20', 120, 440.5
            ON CONFLICT (icao_code, snapshot_date) DO UPDATE SET active_aircraft_count = EXCLUDED.active_aircraft_count;

            INSERT INTO live_airline_snapshots (icao_code, snapshot_date, active_aircraft_count, avg_velocity_ms)
            SELECT 'BAW', '2026-12-22', 145, 452.0 
            ON CONFLICT (icao_code, snapshot_date) DO UPDATE SET active_aircraft_count = EXCLUDED.active_aircraft_count;
            """);

        var latest = await airlineRepo.GetAirlineByIcaoCodeAsync("baw");

        Assert.NotNull(latest);
        Assert.Equal("BAW", latest.IcaoCode);
        Assert.Equal(145, latest.ActiveAircraftCount);
    }
}
