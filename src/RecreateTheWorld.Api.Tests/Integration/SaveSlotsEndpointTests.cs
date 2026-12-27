using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RecreateTheWorld.Api.Core.Persistence;

namespace RecreateTheWorld.Api.Tests.Integration;

[Trait("Level", "Integration")]
[Trait("Type", "Functional")]
public sealed class SaveSlotsEndpointTests
    : IClassFixture<PostgresFixture>,
        IClassFixture<WebApplicationFactory<Program>>
{
    private readonly PostgresFixture _postgres;
    private readonly WebApplicationFactory<Program> _factory;

    public SaveSlotsEndpointTests(
        PostgresFixture postgres,
        WebApplicationFactory<Program> factory
    )
    {
        _postgres = postgres;
        _factory = factory;
    }

    [Fact]
    public async Task GetMySave_WithoutToken_ReturnsUnauthorized()
    {
        var client = CreateClient();

        var response = await client.GetAsync("/api/save-slots/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetMySave_NewAccountWithoutSlot_ReturnsNotFoundProblem()
    {
        var client = CreateClient();
        var token = await RegisterAndGetAccessTokenAsync(
            client,
            "Player",
            $"nosave-{Guid.NewGuid():N}@example.com"
        );
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("/api/save-slots/me");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("RESOURCE_NOT_FOUND", doc.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task CreateAndGetMySave_MultiAccountIsolationAndOverwrite_WorksCorrectly()
    {
        var client = CreateClient();
        var token1 = await RegisterAndGetAccessTokenAsync(
            client,
            "PlayerOne",
            $"save-tk1-{Guid.NewGuid():N}@example.com"
        );
        var token2 = await RegisterAndGetAccessTokenAsync(
            client,
            "PlayerTwo",
            $"save-tk2-{Guid.NewGuid():N}@example.com"
        );

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token1);
        var createRes1 = await client.PostAsJsonAsync(
            "/api/save-slots/me",
            new { className = "Warrior", slotIndex = 1, saveName = "Raito Run" }
        );
        Assert.Equal(HttpStatusCode.Created, createRes1.StatusCode);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token2);
        var createRes2 = await client.PostAsJsonAsync(
            "/api/save-slots/me",
            new { className = "Mage", slotIndex = 1, saveName = "Yuui Run" }
        );
        Assert.Equal(HttpStatusCode.Created, createRes2.StatusCode);

        var getRes2 = await client.GetAsync("/api/save-slots/me");
        Assert.Equal(HttpStatusCode.OK, getRes2.StatusCode);
        using (var doc2 = JsonDocument.Parse(await getRes2.Content.ReadAsStringAsync()))
        {
            Assert.Equal("Mage", doc2.RootElement.GetProperty("className").GetString());
            Assert.Equal("Yuui", doc2.RootElement.GetProperty("characterName").GetString());
            Assert.Equal(100, doc2.RootElement.GetProperty("baseHp").GetInt32());
        }

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token1);
        var getRes1 = await client.GetAsync("/api/save-slots/me");
        Assert.Equal(HttpStatusCode.OK, getRes1.StatusCode);
        using (var doc1 = JsonDocument.Parse(await getRes1.Content.ReadAsStringAsync()))
        {
            Assert.Equal("Warrior", doc1.RootElement.GetProperty("className").GetString());
            Assert.Equal("Raito", doc1.RootElement.GetProperty("characterName").GetString());
            Assert.Equal(200, doc1.RootElement.GetProperty("baseHp").GetInt32());
        }

        var overwriteRes1 = await client.PostAsJsonAsync(
            "/api/save-slots/me",
            new { className = "Archer", slotIndex = 1, saveName = "Zakor Run" }
        );
        Assert.Equal(HttpStatusCode.Created, overwriteRes1.StatusCode);
        using (var docOver = JsonDocument.Parse(await overwriteRes1.Content.ReadAsStringAsync()))
        {
            Assert.Equal("Archer", docOver.RootElement.GetProperty("className").GetString());
            Assert.Equal(120, docOver.RootElement.GetProperty("baseHp").GetInt32());
        }
    }

    [Fact]
    public async Task CreateMySave_UnknownClassName_ReturnsBadRequestProblem()
    {
        var client = CreateClient();
        var token = await RegisterAndGetAccessTokenAsync(
            client,
            "Player",
            $"badclass-{Guid.NewGuid():N}@example.com"
        );
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.PostAsJsonAsync(
            "/api/save-slots/me",
            new { className = "Paladin", slotIndex = 1 }
        );

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(
            "VALIDATION_INVALID_REQUEST",
            doc.RootElement.GetProperty("code").GetString()
        );
    }

    private static async Task<string> RegisterAndGetAccessTokenAsync(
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
        return doc.RootElement.GetProperty("accessToken").GetString()!;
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

        return factory.CreateClient(
            new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") }
        );
    }
}
