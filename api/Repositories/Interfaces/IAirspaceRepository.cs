namespace AeroVault.API.Repositories.Interfaces;

public interface IAirspaceRepository
{
    Task<IEnumerable<AirlineSnapshotDto>> GetAirlineSnapshotsAsync(DateTime? date, CancellationToken ct = default);
    Task<AirlineSnapshotDto?> GetLatestAirlineSnapshotAsync(string icaoCode, CancellationToken ct = default);
    Task<IEnumerable<CountrySnapshotDto>> GetCountrySnapshotsAsync(DateTime? date, CancellationToken ct = default);
}