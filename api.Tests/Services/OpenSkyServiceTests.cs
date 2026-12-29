using System.Net;
using System.Text;
using AeroVault.API.Services.OpenSky;
using Microsoft.Extensions.Logging.Abstractions;

namespace AeroVault.API.Tests.Services;

public class OpenSkyServiceTests
{
    private sealed class StubHttpMessageHandler(string jsonResponse, HttpStatusCode statusCode = HttpStatusCode.OK)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(jsonResponse, Encoding.UTF8, "application/json")
            };
            return Task.FromResult(response);
        }
    }

    private sealed class SingleClientFactory(HttpClient client) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => client;
    }

    [Fact]
    public async Task GetFlightsAsync_MapsOpenSkyStatesArrayIntoDtos()
    {
        const string sampleOpenSkyJson = """
        {
          "time": 1734890000,
          "states": [
            ["406b90", "BAW142  ", "United Kingdom", 1734890000, 1734890000, -4.22, 57.48, 10668.0, false, 235.5, 182.0],
            ["short_row", "TEST"]
          ]
        }
        """;

        var httpClient = new HttpClient(new StubHttpMessageHandler(sampleOpenSkyJson));
        var service = new OpenSkyService(new SingleClientFactory(httpClient));

        var flights = await service.GetFlightsAsync(56.5f, -6.0f, 59.0f, -2.0f);

        var flight = Assert.Single(flights);
        Assert.Equal("406b90", flight.Icao24);
        Assert.Equal("BAW142", flight.Callsign); // Trimmed whitespace
        Assert.Equal("United Kingdom", flight.OriginCountry);
        Assert.Equal(57.48, flight.Latitude);
        Assert.Equal(-4.22, flight.Longitude);
        Assert.Equal(10668.0, flight.BaroAltitudeMeters);
        Assert.Equal(235.5, flight.VelocityMs);
        Assert.Equal(182.0, flight.TrueTrackDegrees);
    }
}
