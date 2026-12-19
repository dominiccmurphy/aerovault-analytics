namespace AeroVault.API.Repositories.Interfaces;

public interface IAircraftRepository
{
    Task<IEnumerable<AircraftModelDto>> GetModelsAsync(string? manufacturer, CancellationToken ct = default);
    Task<AircraftModelDto?> CreateCommercialSpecsAsync(CreateAircraftCommercialDto dto, CancellationToken ct = default);
    Task<AircraftModelDto?> UpdateCommercialSpecsAsync(int modelId, UpdateAircraftCommercialDto dto, CancellationToken ct = default);
    Task<bool> DeleteCommercialSpecsAsync(int modelId, CancellationToken ct = default);
}