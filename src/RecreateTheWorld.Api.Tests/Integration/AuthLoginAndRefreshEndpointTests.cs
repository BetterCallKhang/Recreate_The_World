using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Core.Persistence;
using RecreateTheWorld.Api.Features.Auth.Services;

namespace RecreateTheWorld.Api.Tests.Integration;

[Trait("Level", "Integration")]
[Trait("Type", "Functional")]
public sealed class AuthLoginAndRefreshEndpointTests
    : IClassFixture<PostgresFixture>,
        IClassFixture<WebApplicationFactory<Program>>
{
    private readonly PostgresFixture _postgres;
    private readonly WebApplicationFactory<Program> _factory;

    public AuthLoginAndRefreshEndpointTests(
        PostgresFixture postgres,
        WebApplicationFactory<Program> factory
    )
    {
        _postgres = postgres;
        _factory = factory;
    }

    [Fact]
    public async Task Login_MultiAccountTk1AndTk2_ReturnsIsolatedClaimsAndUpdatesLastLogin()
    {
        var client = CreateClient();
        var email1 = $"tk1-{Guid.NewGuid():N}@example.com";
        var email2 = $"tk2-{Guid.NewGuid():N}@example.com";

        await RegisterAccountAsync(client, "PlayerOne", email1);
        await RegisterAccountAsync(client, "PlayerTwo", email2);

        var res1 = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { email = $"  {email1.ToUpperInvariant()} ", password = "Str0ng!Passw0rd" }
        );
        var res2 = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { email = email2, password = "Str0ng!Passw0rd" }
        );

        Assert.Equal(HttpStatusCode.OK, res1.StatusCode);
        Assert.Equal(HttpStatusCode.OK, res2.StatusCode);

        var body1 = await res1.Content.ReadAsStringAsync();
        var body2 = await res2.Content.ReadAsStringAsync();
        Assert.False(body1.Contains("passwordHash", StringComparison.OrdinalIgnoreCase));

        using var doc1 = JsonDocument.Parse(body1);
        using var doc2 = JsonDocument.Parse(body2);
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var jwt1 = handler.ReadJwtToken(doc1.RootElement.GetProperty("accessToken").GetString()!);
        var jwt2 = handler.ReadJwtToken(doc2.RootElement.GetProperty("accessToken").GetString()!);

        Assert.Equal(email1, jwt1.Claims.First(c => c.Type == "email").Value);
        Assert.Equal(email2, jwt2.Claims.First(c => c.Type == "email").Value);
        Assert.NotEqual(jwt1.Subject, jwt2.Subject);

        await using var dbContext = CreateDbContext();
        var user1 = await dbContext.Users.SingleAsync(u => u.Email == email1);
        var user2 = await dbContext.Users.SingleAsync(u => u.Email == email2);
        Assert.NotNull(user1.LastLoginAt);
        Assert.NotNull(user2.LastLoginAt);
    }

    [Fact]
    public async Task Login_UnknownEmailAndWrongPassword_ReturnUnauthorizedProblem()
    {
        var client = CreateClient();
        var email = $"active-{Guid.NewGuid():N}@example.com";
        await RegisterAccountAsync(client, "Player", email);

        var unknownResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { email = $"missing-{Guid.NewGuid():N}@example.com", password = "Str0ng!Passw0rd" }
        );
        var wrongPasswordResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { email, password = "Wrong!Passw0rd" }
        );

        foreach (var response in new[] { unknownResponse, wrongPasswordResponse })
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.Equal(
                "application/problem+json",
                response.Content.Headers.ContentType?.MediaType
            );
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.Equal("AUTH_INVALID_CREDENTIALS", doc.RootElement.GetProperty("code").GetString());
        }
    }

    [Fact]
    public async Task Login_DisabledAccount_ReturnsForbiddenProblem()
    {
        var client = CreateClient();
        var email = $"disabled-{Guid.NewGuid():N}@example.com";
        var hasher = new BcryptPasswordHasher();

        await using (var dbContext = CreateDbContext())
        {
            dbContext.Users.Add(
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "DisabledUser",
                    Email = email,
                    PasswordHash = hasher.Hash("Str0ng!Passw0rd"),
                    IsActive = false,
                    CreatedAt = DateTime.UtcNow,
                }
            );
            await dbContext.SaveChangesAsync();
        }

        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { email, password = "Str0ng!Passw0rd" }
        );

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("AUTH_ACCOUNT_DISABLED", doc.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Refresh_ValidRefreshToken_ReturnsNewAccessToken()
    {
        var client = CreateClient();
        var email = $"refresh-{Guid.NewGuid():N}@example.com";
        var (_, refreshToken) = await RegisterAccountAsync(client, "Player", email);

        var response = await client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = doc.RootElement;
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("accessToken").GetString()));
        Assert.True(root.GetProperty("expiresIn").GetInt32() > 0);
    }

    [Fact]
    public async Task Refresh_AccessTokenOrInvalidToken_ReturnsUnauthorizedProblem()
    {
        var client = CreateClient();
        var email = $"refresh-bad-{Guid.NewGuid():N}@example.com";
        var (accessToken, _) = await RegisterAccountAsync(client, "Player", email);

        var usingAccessToken = await client.PostAsJsonAsync(
            "/api/auth/refresh",
            new { refreshToken = accessToken }
        );
        var usingInvalidToken = await client.PostAsJsonAsync(
            "/api/auth/refresh",
            new { refreshToken = "not-a-valid-jwt" }
        );

        foreach (var response in new[] { usingAccessToken, usingInvalidToken })
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.Equal(
                "application/problem+json",
                response.Content.Headers.ContentType?.MediaType
            );
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.Equal(
                "AUTH_INVALID_REFRESH_TOKEN",
                doc.RootElement.GetProperty("code").GetString()
            );
        }
    }

    private static async Task<(string AccessToken, string RefreshToken)> RegisterAccountAsync(
        HttpClient client,
        string username,
        string email
    )
    {
        var response = await client.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                username,
                email,
                password = "Str0ng!Passw0rd",
                confirmPassword = "Str0ng!Passw0rd",
            }
        );
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = doc.RootElement;
        return (
            root.GetProperty("accessToken").GetString()!,
            root.GetProperty("refreshToken").GetString()!
        );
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
