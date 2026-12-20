using AeroVault.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;
using web_api.Models;

[ApiController]
[Route("api/[controller]")]
public class LiveRadarController(ILiveRadarService liveRadarService,
    ILogger<LiveRadarController> logger) : ControllerBase
{
    private static readonly JsonSerializerOptions SseJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    [HttpGet("stream")]
    public async Task<IActionResult> Get(
        [FromQuery] float? lamin,
        [FromQuery] float? lomin,
        [FromQuery] float? lamax,
        [FromQuery] float? lomax,
        CancellationToken cancellationToken)
    {
        if (lamin is null || lamax is null || lomin is null || lomax is null)
            return BadRequest("Invalid parameters supplied.");
        if (lamin >= lamax)
            return BadRequest("Minimum Latitude must be less than Maximum Latitude.");
        if (lomin >= lomax)
            return BadRequest("Minimum Longitude must be less than Maximum Longitude.");

        Response.Headers.ContentType = "text/event-stream";
        Response.Headers.CacheControl = "no-cache";
        Response.Headers.Connection = "keep-alive"; 

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(20));

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var liveFlights = await liveRadarService.GetFlightsAsync(
                    lamin.Value, lomin.Value, lamax.Value, lomax.Value, cancellationToken);

                var json = JsonSerializer.Serialize(liveFlights, SseJsonOptions);
                await Response.WriteAsync($"data: {json}\n\n", cancellationToken);
                await Response.Body.FlushAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to fetch or stream live radar data.");
            }

            try
            {
                await timer.WaitForNextTickAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        return new EmptyResult();
    }
}