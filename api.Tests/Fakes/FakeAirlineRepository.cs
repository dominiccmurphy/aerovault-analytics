using AeroVault.API.Repositories.Interfaces;

namespace AeroVault.API.Tests.Fakes;

public class FakeAirlineRepository : IAirlineRepository
{
    public List<AirlineSnapshotDto> Snapshots { get; } = [];

    public Task<AirlineSnapshotDto?> GetAirlineByIcaoCodeAsync(string? icaoCode, CancellationToken ct = default)
    {
        var match = Snapshots
            .Where(s => icaoCode is null || s.IcaoCode.Equals(icaoCode, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(s => s.SnapshotDate)
            .FirstOrDefault();

        return Task.FromResult(match);
    }

    public Task<IEnumerable<AirlineSnapshotDto>> GetAirlinesBySnapshotDateAsync(DateTime? date, CancellationToken ct = default)
    {
        if (Snapshots.Count == 0)
            return Task.FromResult(Enumerable.Empty<AirlineSnapshotDto>());

        var targetDate = date?.Date ?? Snapshots.Max(s => s.SnapshotDate.Date);
        var results = Snapshots
            .Where(s => s.SnapshotDate.Date == targetDate)
            .OrderByDescending(s => s.ActiveAircraftCount);

        return Task.FromResult<IEnumerable<AirlineSnapshotDto>>(results);
    }
}
