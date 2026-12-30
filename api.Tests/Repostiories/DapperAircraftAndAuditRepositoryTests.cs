using AeroVault.API.Repositories.Dapper;
using AeroVault.API.Tests.Fixtures;
using Dapper;

namespace AeroVault.API.Tests.Repositories;

[Collection("PostgresCollection")]
public class DapperAircraftAndAuditRepositoryTests(PostgresFixture fixture) : IAsyncLifetime
{
    public Task InitializeAsync() => fixture.ResetDatabaseAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    private async Task<(int ModelId, string ModelName)> SeedTestModelAsync()
    {
        var modelName = $"777-TEST-{Guid.NewGuid():N}"[..17];
        await using var conn = await fixture.DataSource.OpenConnectionAsync();
        var modelId = await conn.ExecuteScalarAsync<int>(
            """
            INSERT INTO aircraft_models (manufacturer_id, model_name, aircraft_class, max_speed_knots, max_range_nm)
            VALUES (1, @ModelName, 'Fixed-wing Aircraft', 515, 7370)
            RETURNING model_id;
            """,
            new { ModelName = modelName });

        return (modelId, modelName);
    }

    [Fact]
    public async Task CreateCommercialSpecsAsync_WhenModelExists_PersistsAndLogsInsertAudit()
    {
        var aircraftRepo = new DapperAircraftRepository(fixture.DataSource);
        var auditRepo = new DapperAuditRepository(fixture.DataSource);

        // 1. Seed a test aircraft model
        var (modelId, modelName) = await SeedTestModelAsync();

        // 2. CREATE commercial specs -> verify record created
        var created = await aircraftRepo.CreateCommercialSpecsAsync(
            new CreateAircraftCommercialDto { ModelId = modelId, PassengerCapacity = 396, PriceMillionsUsd = 375.5m }
        );

        Assert.NotNull(created);
        Assert.Equal(modelName, created.ModelName);
        Assert.Equal(396, created.PassengerCapacity);
        Assert.Equal(375.5m, created.PriceMillionsUsd);
        
        // 3. Verify PostgreSQL trigger wrote INSERT action
        var logs = (await auditRepo.GetRecentLogsAsync(20)).ToList();
        Assert.Contains(logs, l => l.RecordKey.Contains(modelName) && l.Action == "INSERT");
    }

    [Fact]
    public async Task UpdateCommercialSpecsAsync_WhenSpecsExist_UpdatesAndLogsUpdateAudit()
    {
        var aircraftRepo = new DapperAircraftRepository(fixture.DataSource);
        var auditRepo = new DapperAuditRepository(fixture.DataSource);

        // 1. Seed a test aircraft model
        var (modelId, modelName) = await SeedTestModelAsync();

        // 2. CREATE commercial specs
        var created = await aircraftRepo.CreateCommercialSpecsAsync(
            new CreateAircraftCommercialDto { ModelId = modelId, PassengerCapacity = 396, PriceMillionsUsd = 375.5m }
        );

        
        // 3. UPDATE commercial specs -> verify view & UPDATE audit log
        var updated = await aircraftRepo.UpdateCommercialSpecsAsync(
            modelId,
            new UpdateAircraftCommercialDto { PassengerCapacity = 410, PriceMillionsUsd = 380.0m }
        );

        Assert.NotNull(updated);
        Assert.Equal(410, updated.PassengerCapacity);
        Assert.Equal(380.0m, updated.PriceMillionsUsd);

        // 4. Verify PostgreSQL trigger wrote INSERT action
        var logs = (await auditRepo.GetRecentLogsAsync(20)).ToList();
        Assert.Contains(logs, l => l.RecordKey.Contains(modelName) && l.Action == "UPDATE");
    }

    [Fact]
    public async Task UpdateCommercialSpecsAsync_WhenSpecsDoNotExist_ReturnsNull()
    {
        var aircraftRepo = new DapperAircraftRepository(fixture.DataSource);

        // 1. Seed a test aircraft model
        var (modelId, modelName) = await SeedTestModelAsync();

        // 2. UPDATE commercial specs -> verify returns null if empty record
        var updated = await aircraftRepo.UpdateCommercialSpecsAsync(
            modelId,
            new UpdateAircraftCommercialDto { PassengerCapacity = 410, PriceMillionsUsd = 380.0m }
        );

        Assert.Null(updated);
    }

    [Fact]
    public async Task DeleteCommercialSpecsAsync_WhenSpecsExist_DeletesAndLogsDeleteAudit()
    {
        var aircraftRepo = new DapperAircraftRepository(fixture.DataSource);
        var auditRepo = new DapperAuditRepository(fixture.DataSource);

        // 1. Seed a test aircraft model
        var (modelId, modelName) = await SeedTestModelAsync();

        // 2. CREATE commercial specs
        var created = await aircraftRepo.CreateCommercialSpecsAsync(
            new CreateAircraftCommercialDto { ModelId = modelId, PassengerCapacity = 396, PriceMillionsUsd = 375.5m }
        );

        // 3. DELETE commercial specs -> verify true & DELETE audit log
        var deleted = await aircraftRepo.DeleteCommercialSpecsAsync(modelId);
        Assert.True(deleted);

        // 4. Verify PostgreSQL trigger wrote DELETE action
        var logs = (await auditRepo.GetRecentLogsAsync(20)).ToList();
        Assert.Contains(logs, l => l.RecordKey.Contains(modelName) && l.Action == "DELETE");
    }

    [Fact]
    public async Task DeleteCommercialSpecsAsync_WhenSpecsDoNotExist_ReturnsFalse()
    {
        var aircraftRepo = new DapperAircraftRepository(fixture.DataSource);

        // 1. Seed a test aircraft model
        var (modelId, modelName) = await SeedTestModelAsync();

        // 2. DELETE commercial specs -> verify false
        var deleted = await aircraftRepo.DeleteCommercialSpecsAsync(modelId);
        Assert.False(deleted);
    }
}
