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
            .OrderBy(ExtractMigrationVersion)
            .ThenBy(Path.GetFileName, StringComparer.Ordinal);

        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();

        foreach (var migrationFile in migrationFiles)
        {
            var sql = await File.ReadAllTextAsync(migrationFile);
            await using var command = new NpgsqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }
    }

    private static int ExtractMigrationVersion(string filePath)
    {
        var fileName = Path.GetFileName(filePath);
        var separatorIndex = fileName.IndexOf("__", StringComparison.Ordinal);
        if (
            fileName.Length > 1
            && (fileName[0] == 'V' || fileName[0] == 'v')
            && separatorIndex > 1
            && int.TryParse(fileName.AsSpan(1, separatorIndex - 1), out var version)
        )
        {
            return version;
        }

        return int.MaxValue;
    }
}
