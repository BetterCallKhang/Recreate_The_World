using Npgsql;
using Testcontainers.PostgreSql;

namespace RecreateTheWorld.Api.Tests.Integration;

public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .Build();

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        await ApplyMigrationsAsync();
    }

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();

    private async Task ApplyMigrationsAsync()
    {
        var migrationsDirectory = Path.Combine(AppContext.BaseDirectory, "migrations");
        var migrationFiles = Directory
            .GetFiles(migrationsDirectory, "V*.sql")
            .OrderBy(Path.GetFileName);

        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();

        foreach (var migrationFile in migrationFiles)
        {
            var sql = await File.ReadAllTextAsync(migrationFile);
            await using var command = new NpgsqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }
    }
}
