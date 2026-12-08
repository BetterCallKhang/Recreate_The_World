using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Core.Persistence;

namespace RecreateTheWorld.Api.Tests.Integration;

[Trait("Level", "Integration")]
[Trait("Type", "Functional")]
public sealed class AuthRegisterEndpointTests
    : IClassFixture<PostgresFixture>,
        IClassFixture<WebApplicationFactory<Program>>
{
    private readonly PostgresFixture _postgres;
    private readonly WebApplicationFactory<Program> _factory;

    public AuthRegisterEndpointTests(
        PostgresFixture postgres,
        WebApplicationFactory<Program> factory
    )
    {
        _postgres = postgres;
        _factory = factory;
    }

    [Fact]
    public async Task Register_ValidRequest_ReturnsCreatedWithTokens()
    {
        var client = CreateClient();
        var email = $"player-{Guid.NewGuid():N}@example.com";

        var response = await client.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                username = "Player",
                email,
                password = "Str0ng!Passw0rd",
                confirmPassword = "Str0ng!Passw0rd",
            }
        );

        var rawBody = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        using var document = JsonDocument.Parse(rawBody);
        var root = document.RootElement;

        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("accessToken").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("refreshToken").GetString()));
        Assert.Equal("Bearer", root.GetProperty("tokenType").GetString());
        Assert.True(root.GetProperty("expiresIn").GetInt32() > 0);
        Assert.True(root.GetProperty("refreshExpiresIn").GetInt32() > 0);
        Assert.False(rawBody.Contains("passwordHash", StringComparison.OrdinalIgnoreCase));

        await using var dbContext = CreateDbContext();
        var savedUser = await dbContext.Users.SingleAsync(user =>
            user.Email == email.ToLowerInvariant()
        );
        Assert.Equal("Player", savedUser.Username);
        Assert.True(savedUser.IsActive);
        Assert.NotEqual("Str0ng!Passw0rd", savedUser.PasswordHash);
    }

    [Fact]
    public async Task Register_InvalidRequest_ReturnsValidationProblem()
    {
        var client = CreateClient();

        var invalidRequests = new object[]
        {
            new
            {
                username = "Player",
                email = "not-an-email",
                password = "Str0ng!Passw0rd",
                confirmPassword = "Str0ng!Passw0rd",
            },
            new
            {
                username = "Player",
                email = "player@example.com",
                password = "weak",
                confirmPassword = "weak",
            },
            new
            {
                username = "Player",
                email = "player@example.com",
                password = "Str0ng!Passw0rd",
                confirmPassword = "Different!Passw0rd1",
            },
            new { },
        };

        var expectedFields = new[] { "email", "password", "confirmPassword", null };

        for (var index = 0; index < invalidRequests.Length; index++)
        {
            var response = await client.PostAsJsonAsync(
                "/api/auth/register",
                invalidRequests[index]
            );

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal(
                "application/problem+json",
                response.Content.Headers.ContentType?.MediaType
            );

            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var root = document.RootElement;

            Assert.Equal("VALIDATION_INVALID_REQUEST", root.GetProperty("code").GetString());
            var errors = root.GetProperty("errors");
            Assert.Equal(JsonValueKind.Array, errors.ValueKind);

            if (expectedFields[index] is null)
            {
                var fields = errors
                    .EnumerateArray()
                    .Select(error => error.GetProperty("field").GetString())
                    .ToArray();

                Assert.Contains("username", fields);
                Assert.Contains("email", fields);
                Assert.Contains("password", fields);
                Assert.Contains("confirmPassword", fields);
            }
            else
            {
                Assert.Contains(
                    errors.EnumerateArray(),
                    error => error.GetProperty("field").GetString() == expectedFields[index]
                );
            }
        }
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsConflictProblem()
    {
        var client = CreateClient();
        var email = $"duplicate-{Guid.NewGuid():N}@example.com";

        await using (var dbContext = CreateDbContext())
        {
            dbContext.Users.Add(
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "Existing",
                    Email = email,
                    PasswordHash = "hashed-password",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                }
            );
            await dbContext.SaveChangesAsync();
        }

        var response = await client.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                username = "Player",
                email,
                password = "Str0ng!Passw0rd",
                confirmPassword = "Str0ng!Passw0rd",
            }
        );

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = document.RootElement;

        Assert.Equal(409, root.GetProperty("status").GetInt32());
        Assert.Equal("RESOURCE_CONFLICT", root.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("traceId").GetString()));
    }

    private HttpClient CreateClient()
    {
        var factory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.AddDbContext<AppDbContext>(options =>
                    options.UseNpgsql(_postgres.ConnectionString)
                );
            });
        });

        return factory.CreateClient();
    }

    private AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_postgres.ConnectionString)
            .Options;

        return new AppDbContext(options);
    }
}
