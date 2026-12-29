using AeroVault.API.Controllers;
using AeroVault.API.Tests.Fakes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace AeroVault.API.Tests.Controllers;

public class AircraftCommercialControllerTests
{
    private static AircraftCommercialController CreateController(FakeAircraftRepository repo) =>
        new(repo, NullLogger<AircraftCommercialController>.Instance);

    [Fact]
    public async Task Create_WhenModelExists_ReturnsOkWithUpdatedSpecs()
    {
        var repo = new FakeAircraftRepository();
        repo.Models.Add(new AircraftModelDto { ModelId = 1, Manufacturer = "Boeing", ModelName = "787-9" });
        var controller = CreateController(repo);

        var result = await controller.Create(
            new CreateAircraftCommercialDto { ModelId = 1, PassengerCapacity = 290, PriceMillionsUsd = 292.5m },
            CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<AircraftModelDto>(okResult.Value);
        Assert.Equal(290, dto.PassengerCapacity);
        Assert.Equal(292.5m, dto.PriceMillionsUsd);
    }

    [Fact]
    public async Task Create_WhenModelDoesNotExist_ReturnsNotFound()
    {
        var controller = CreateController(new FakeAircraftRepository());

        var result = await controller.Create(
            new CreateAircraftCommercialDto { ModelId = 999, PassengerCapacity = 180 },
            CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Update_WhenModelExists_ReturnsOk()
    {
        var repo = new FakeAircraftRepository();
        repo.Models.Add(new AircraftModelDto { ModelId = 2, Manufacturer = "Airbus", ModelName = "A350-900", PassengerCapacity = 300 });
        var controller = CreateController(repo);

        var result = await controller.Update(
            2,
            new UpdateAircraftCommercialDto { PassengerCapacity = 325, PriceMillionsUsd = 317.4m },
            CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<AircraftModelDto>(okResult.Value);
        Assert.Equal(325, dto.PassengerCapacity);
        Assert.Equal(317.4m, dto.PriceMillionsUsd);
    }

    [Fact]
    public async Task Delete_WhenModelExists_ReturnsNoContent()
    {
        var repo = new FakeAircraftRepository();
        repo.Models.Add(new AircraftModelDto { ModelId = 3, Manufacturer = "Embraer", ModelName = "E195-E2", PassengerCapacity = 132 });
        var controller = CreateController(repo);

        var result = await controller.Delete(3, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_WhenModelDoesNotExist_ReturnsNotFound()
    {
        var controller = CreateController(new FakeAircraftRepository());

        var result = await controller.Delete(404, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }
}
