namespace AeroVault.API.Repositories.Interfaces;

public interface ICountryRepository
{
    Task<IEnumerable<CountrySnapshotDto>> GetCountryInfoBySnapshotDateAsync(DateTime? date, CancellationToken ct = default);
}