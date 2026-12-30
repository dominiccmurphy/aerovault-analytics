using AeroVault.API.Repositories.Dapper;
using AeroVault.API.Tests.Fixtures;
using Dapper;

namespace AeroVault.API.Tests.Repositories;

[Collection("PostgresCollection")]
public class DapperAirlineRepositoryTests(PostgresFixture fixture) : IAsyncLifetime
{
    public Task InitializeAsync() => fixture.ResetDatabaseAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task GetAirlineByIcaoCodeAsync_ReturnsLatestSnapshotCaseInsensitively()
    {
        var airlineRepo = new DapperAirlineRepository(fixture.DataSource);
        var icao_code = $"BAW-{Guid.NewGuid():N}"[..10];

        await using var conn = await fixture.DataSource.OpenConnectionAsync();
        await conn.ExecuteAsync(
            $"""
            INSERT INTO live_airline_snapshots (icao_code, snapshot_date, active_aircraft_count, avg_velocity_ms)
            SELECT '{icao_code}', '2026-12-20', 120, 440.5
            ON CONFLICT (icao_code, snapshot_date) DO UPDATE SET active_aircraft_count = EXCLUDED.active_aircraft_count;

            INSERT INTO live_airline_snapshots (icao_code, snapshot_date, active_aircraft_count, avg_velocity_ms)
            SELECT '{icao_code}', '2026-12-22', 145, 452.0 
            ON CONFLICT (icao_code, snapshot_date) DO UPDATE SET active_aircraft_count = EXCLUDED.active_aircraft_count;
            """);

        var latest = await airlineRepo.GetAirlineByIcaoCodeAsync(icao_code.ToLower());

        Assert.NotNull(latest);
        Assert.Equal(icao_code, latest.IcaoCode);
        Assert.Equal(145, latest.ActiveAircraftCount);
    }

    [Theory]
    [InlineData("2026-12-20", 2)]
    [InlineData("2026-12-22", 1)]
    [InlineData(null, 3)]
    public async Task GetAirlinesBySnapshotDateAsync_ReturnsCorrectSnapshotDate(string? dateString, int expectedRecordCount)
    {
        var airlineRepo = new DapperAirlineRepository(fixture.DataSource);
        DateTime? dt = dateString == null ? null : DateTime.Parse(dateString);

        await using var conn = await fixture.DataSource.OpenConnectionAsync();
        await conn.ExecuteAsync(
            $"""
            INSERT INTO live_airline_snapshots (icao_code, snapshot_date, active_aircraft_count, avg_velocity_ms)
            SELECT 'BAW', '2026-12-20', 120, 440.5
            ON CONFLICT (icao_code, snapshot_date) DO UPDATE SET active_aircraft_count = EXCLUDED.active_aircraft_count;

            INSERT INTO live_airline_snapshots (icao_code, snapshot_date, active_aircraft_count, avg_velocity_ms)
            SELECT 'EZY', '2026-12-20', 120, 440.5
            ON CONFLICT (icao_code, snapshot_date) DO UPDATE SET active_aircraft_count = EXCLUDED.active_aircraft_count;


            INSERT INTO live_airline_snapshots (icao_code, snapshot_date, active_aircraft_count, avg_velocity_ms)
            SELECT 'BAW', '2026-12-22', 145, 452.0 
            ON CONFLICT (icao_code, snapshot_date) DO UPDATE SET active_aircraft_count = EXCLUDED.active_aircraft_count;



            INSERT INTO live_airline_snapshots (icao_code, snapshot_date, active_aircraft_count, avg_velocity_ms)
            SELECT 'BAW', '2026-12-24', 120, 440.5
            ON CONFLICT (icao_code, snapshot_date) DO UPDATE SET active_aircraft_count = EXCLUDED.active_aircraft_count;

            INSERT INTO live_airline_snapshots (icao_code, snapshot_date, active_aircraft_count, avg_velocity_ms)
            SELECT 'EZY', '2026-12-24', 120, 440.5
            ON CONFLICT (icao_code, snapshot_date) DO UPDATE SET active_aircraft_count = EXCLUDED.active_aircraft_count;

            INSERT INTO live_airline_snapshots (icao_code, snapshot_date, active_aircraft_count, avg_velocity_ms)
            SELECT 'VIR', '2026-12-24', 120, 440.5
            ON CONFLICT (icao_code, snapshot_date) DO UPDATE SET active_aircraft_count = EXCLUDED.active_aircraft_count;

            """);

        var records = await airlineRepo.GetAirlinesBySnapshotDateAsync(dt);
        
        Assert.NotNull(records);
        Assert.Equal(expectedRecordCount, records.Count());
    }
}
