using AeroVault.API.Repositories.Interfaces;

namespace AeroVault.API.Tests.Fakes;

public class FakeAircraftRepository : IAircraftRepository
{
    public List<AircraftModelDto> Models { get; } = [];

    public Task<IEnumerable<AircraftModelDto>> GetModelsAsync(string? manufacturer, CancellationToken ct = default)
    {
        var query = Models.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(manufacturer))
        {
            query = query.Where(m => m.Manufacturer.Equals(manufacturer, StringComparison.OrdinalIgnoreCase));
        }
        return Task.FromResult(query);
    }

    public Task<AircraftModelDto?> CreateCommercialSpecsAsync(CreateAircraftCommercialDto dto, CancellationToken ct = default)
    {
        var model = Models.FirstOrDefault(m => m.ModelId == dto.ModelId);
        if (model is null) return Task.FromResult<AircraftModelDto?>(null);

        model.PassengerCapacity = dto.PassengerCapacity;
        model.PriceMillionsUsd = dto.PriceMillionsUsd;
        return Task.FromResult<AircraftModelDto?>(model);
    }

    public Task<AircraftModelDto?> UpdateCommercialSpecsAsync(int modelId, UpdateAircraftCommercialDto dto, CancellationToken ct = default)
    {
        var model = Models.FirstOrDefault(m => m.ModelId == modelId);
        if (model is null) return Task.FromResult<AircraftModelDto?>(null);

        model.PassengerCapacity = dto.PassengerCapacity;
        model.PriceMillionsUsd = dto.PriceMillionsUsd;
        return Task.FromResult<AircraftModelDto?>(model);
    }

    public Task<bool> DeleteCommercialSpecsAsync(int modelId, CancellationToken ct = default)
    {
        var model = Models.FirstOrDefault(m => m.ModelId == modelId);
        if (model is null) return Task.FromResult(false);

        model.PassengerCapacity = null;
        model.PriceMillionsUsd = null;
        return Task.FromResult(true);
    }
}
