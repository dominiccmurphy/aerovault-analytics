using AeroVault.API.Services.Interfaces;
using web_api.Models;

namespace AeroVault.API.Tests.Fakes;

public class FakeLiveRadarService : ILiveRadarService
{
    public List<LiveFlightDto> FlightsToReturn { get; set; } = [];
    public Exception? ExceptionToThrow { get; set; }

    public Task<IReadOnlyList<LiveFlightDto>> GetFlightsAsync(
        float lamin, float lomin, float lamax, float lomax, CancellationToken ct = default)
    {
        if (ExceptionToThrow is not null)
            throw ExceptionToThrow;

        return Task.FromResult<IReadOnlyList<LiveFlightDto>>(FlightsToReturn);
    }
}
