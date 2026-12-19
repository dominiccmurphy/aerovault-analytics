namespace AeroVault.API.Repositories.Interfaces;

public interface IAirlineRepository
{
    Task<AirlineSnapshotDto?> GetAirlineByIcaoCodeAsync(string? icaoCode, CancellationToken ct = default);
    Task<IEnumerable<AirlineSnapshotDto>> GetAirlinesBySnapshotDateAsync(DateTime? date, CancellationToken ct = default);
}