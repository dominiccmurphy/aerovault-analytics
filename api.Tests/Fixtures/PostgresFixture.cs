using Dapper;
using Npgsql;
using Testcontainers.PostgreSql;

namespace AeroVault.API.Tests.Fixtures;

public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:15-alpine")
        .WithDatabase("aerovault_test")
        .WithUsername("testuser")
        .WithPassword("testpass")
        .Build();

    public NpgsqlDataSource DataSource { get; private set; } = default!;

    public async Task InitializeAsync()
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        await _container.StartAsync();
        DataSource = NpgsqlDataSource.Create(_container.GetConnectionString());

        // Execute your real schema and seed SQL files
        var repoRoot = FindRepoRoot();
        var schemaSql = await File.ReadAllTextAsync(Path.Combine(repoRoot, "sql", "01_schema.sql"));
        var seedSql = await File.ReadAllTextAsync(Path.Combine(repoRoot, "sql", "02_seed.sql"));

        await using var conn = await DataSource.OpenConnectionAsync();
        await conn.ExecuteAsync(schemaSql);
        await conn.ExecuteAsync(seedSql);
    }

    public async Task DisposeAsync()
    {
        await DataSource.DisposeAsync();
        await _container.DisposeAsync();
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "sql")))
        {
            dir = dir.Parent;
        }
        return dir?.FullName ?? throw new DirectoryNotFoundException("Could not locate sql directory.");
    }

    public async Task ResetDatabaseAsync()
    {
        await using var conn = await DataSource.OpenConnectionAsync();
        await conn.ExecuteAsync(
            """
            TRUNCATE TABLE
                audit_logs,
                aircraft_commercial_specs,
                aircraft_models,
                live_airline_snapshots,
                live_airspace_snapshots
            RESTART IDENTITY CASCADE;
            """);
    }
}

[CollectionDefinition("PostgresCollection")]
public class PostgresCollection : ICollectionFixture<PostgresFixture>;
