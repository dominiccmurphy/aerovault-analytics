using System.Text.Json;
using System.Text.Json.Serialization;
using AeroVault.API.Services.Interfaces;
using web_api.Models;

namespace AeroVault.API.Services.OpenSky;

public class OpenSkyService(
    IHttpClientFactory httpClientFactory,
    ILogger<OpenSkyService> logger) : ILiveRadarService
{
    private sealed class OpenSkyResponse
    {
        [JsonPropertyName("time")]
        public long Time { get; set; }

        [JsonPropertyName("states")]
        public List<List<JsonElement>>? States { get; set; }
    }

    public async Task<IReadOnlyList<LiveFlightDto>> GetFlightsAsync(
        float lamin,
        float lomin,
        float lamax,
        float lomax,
        CancellationToken ct = default)
    {
        var url = $"https://opensky-network.org/api/states/all?lamin={lamin}&lomin={lomin}&lamax={lamax}&lomax={lomax}";
        var client = httpClientFactory.CreateClient();

        using var response = await client.GetAsync(url, ct);
        response.EnsureSuccessStatusCode();

        var jsonString = await response.Content.ReadAsStringAsync(ct);
        var data = JsonSerializer.Deserialize<OpenSkyResponse>(jsonString);

        var flights = new List<LiveFlightDto>();
        if (data?.States is null) return flights;

        foreach (var flight in data.States)
        {
            if (flight.Count < 11) continue;

            string icao24 = flight[0].GetString() ?? "";
            string callsign = flight[1].GetString()?.Trim() ?? icao24;
            string originCountry = flight[2].GetString() ?? "Unknown";
            double? longitude = flight[5].ValueKind != JsonValueKind.Null ? flight[5].GetDouble() : null;
            double? latitude = flight[6].ValueKind != JsonValueKind.Null ? flight[6].GetDouble() : null;
            double? baroAltitude = flight[7].ValueKind != JsonValueKind.Null ? flight[7].GetDouble() : null;
            double? velocity = flight[9].ValueKind != JsonValueKind.Null ? flight[9].GetDouble() : null;
            double track = flight[10].ValueKind != JsonValueKind.Null ? flight[10].GetDouble() : 0.0;

            flights.Add(new LiveFlightDto(
                icao24, callsign, originCountry,
                latitude, longitude, baroAltitude, velocity, track));
        }

        return flights;
    }
}