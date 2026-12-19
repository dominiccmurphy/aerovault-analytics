using Dapper;
using Npgsql;
using AeroVault.API.Repositories.Interfaces;

namespace AeroVault.API.Repositories.Dapper;

public class DapperAircraftRepository(NpgsqlDataSource dataSource) : IAircraftRepository
{
    public async Task<IEnumerable<AircraftModelDto>> GetModelsAsync(string? manufacturer, CancellationToken ct = default)
    {
        await using var conn = await dataSource.OpenConnectionAsync(ct);
        var cmd = new CommandDefinition(
            @"SELECT *
              FROM vw_aircraft_analytics
              WHERE (@Manufacturer::text IS NULL OR LOWER(manufacturer) = LOWER(@Manufacturer::text))
              ORDER BY manufacturer, model_name;",
            new { Manufacturer = manufacturer },
            cancellationToken: ct
        );
        return await conn.QueryAsync<AircraftModelDto>(cmd);
    }

    public async Task<AircraftModelDto?> CreateCommercialSpecsAsync(CreateAircraftCommercialDto dto, CancellationToken ct = default)
    {
        await using var conn = await dataSource.OpenConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);

        var insertCmd = new CommandDefinition(
            @"INSERT INTO aircraft_commercial_specs (
                manufacturer_id, model_name, passenger_capacity, price_millions_usd
              )
              SELECT md.manufacturer_id, md.model_name, @PassengerCapacity, @PriceMillionsUsd
              FROM aircraft_models AS md
              WHERE md.model_id = @ModelId;",
            new { dto.ModelId, dto.PassengerCapacity, dto.PriceMillionsUsd },
            transaction: tx,
            cancellationToken: ct
        );

        var rows = await conn.ExecuteAsync(insertCmd);
        if (rows == 0) return null;

        var selectCmd = new CommandDefinition(
            "SELECT * FROM vw_aircraft_analytics WHERE model_id = @ModelId;",
            new { dto.ModelId },
            transaction: tx,
            cancellationToken: ct
        );

        var fullModel = await conn.QuerySingleAsync<AircraftModelDto>(selectCmd);
        await tx.CommitAsync(ct);
        return fullModel;
    }

    public async Task<AircraftModelDto?> UpdateCommercialSpecsAsync(int modelId, UpdateAircraftCommercialDto dto, CancellationToken ct = default)
    {
        await using var conn = await dataSource.OpenConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);

        var updateCmd = new CommandDefinition(
            @"UPDATE aircraft_commercial_specs AS c
              SET passenger_capacity = @PassengerCapacity,
                  price_millions_usd = @PriceMillionsUsd
              FROM aircraft_models md
              WHERE md.model_name = c.model_name
                AND md.manufacturer_id = c.manufacturer_id
                AND md.model_id = @Id;",
            new { Id = modelId, dto.PassengerCapacity, dto.PriceMillionsUsd },
            transaction: tx,
            cancellationToken: ct
        );

        var rows = await conn.ExecuteAsync(updateCmd);
        if (rows == 0) return null;

        var selectCmd = new CommandDefinition(
            "SELECT * FROM vw_aircraft_analytics WHERE model_id = @ModelId;",
            new { ModelId = modelId },
            transaction: tx,
            cancellationToken: ct
        );

        var fullModel = await conn.QuerySingleAsync<AircraftModelDto>(selectCmd);
        await tx.CommitAsync(ct);
        return fullModel;
    }

    public async Task<bool> DeleteCommercialSpecsAsync(int modelId, CancellationToken ct = default)
    {
        await using var conn = await dataSource.OpenConnectionAsync(ct);
        var deleteCmd = new CommandDefinition(
            @"DELETE FROM aircraft_commercial_specs AS c
              USING aircraft_models AS md
              WHERE md.model_name = c.model_name
                AND md.manufacturer_id = c.manufacturer_id
                AND md.model_id = @Id;",
            new { Id = modelId },
            cancellationToken: ct
        );

        var rowsAffected = await conn.ExecuteAsync(deleteCmd);
        return rowsAffected > 0;
    }
}