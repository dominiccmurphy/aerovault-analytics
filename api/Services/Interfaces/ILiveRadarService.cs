using web_api.Models;

namespace AeroVault.API.Services.Interfaces;

public interface ILiveRadarService
{
    Task<IReadOnlyList<LiveFlightDto>> GetFlightsAsync(
        float lamin,
        float lomin,
        float lamax,
        float lomax,
        CancellationToken ct = default);
}