using AeroVault.API.Tests.Fakes;
using Microsoft.AspNetCore.Mvc;

namespace AeroVault.API.Tests.Controllers;

public class AirlinesControllerTests
{
    [Fact]
    public async Task GetByIcaoCode_WhenFound_ReturnsLatestSnapshot()
    {
        var repo = new FakeAirlineRepository();
        repo.Snapshots.Add(new AirlineSnapshotDto
        {
            IcaoCode = "BAW",
            AirlineName = "British Airways",
            SnapshotDate = new DateTime(2026, 12, 22),
            ActiveAircraftCount = 142
        });
        repo.Snapshots.Add(new AirlineSnapshotDto
        {
            IcaoCode = "BAW",
            AirlineName = "British Airways",
            SnapshotDate = new DateTime(2026, 12, 20),
            ActiveAircraftCount = 136
        });
        
        var controller = new Airlines(repo);

        var result = await controller.Get("baw", CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<AirlineSnapshotDto>(okResult.Value);
        Assert.Equal("BAW", dto.IcaoCode);
        Assert.Equal(142, dto.ActiveAircraftCount);
    }

    [Fact]
    public async Task GetByIcaoCode_WhenMissing_ReturnsNotFound()
    {
        var controller = new Airlines(new FakeAirlineRepository());

        var result = await controller.Get("XYZ", CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }
}
