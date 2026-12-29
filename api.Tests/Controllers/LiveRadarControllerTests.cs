using AeroVault.API.Controllers;
using AeroVault.API.Tests.Fakes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace AeroVault.API.Tests.Controllers;

public class LiveRadarControllerTests
{
    private static LiveRadarController CreateController() =>
        new(new FakeLiveRadarService(), NullLogger<LiveRadarController>.Instance);

    [Theory]
    [InlineData(null, -6.0f, 59.0f, -2.0f)]
    [InlineData(56.5f, null, 59.0f, -2.0f)]
    [InlineData(60.0f, -6.0f, 59.0f, -2.0f)] // lamin >= lamax
    [InlineData(56.5f, -1.0f, 59.0f, -2.0f)] // lomin >= lomax
    public async Task Stream_WithInvalidCoordinates_ReturnsBadRequest(
        float? lamin, float? lomin, float? lamax, float? lomax)
    {
        var controller = CreateController();

        var result = await controller.Get(lamin, lomin, lamax, lomax, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
