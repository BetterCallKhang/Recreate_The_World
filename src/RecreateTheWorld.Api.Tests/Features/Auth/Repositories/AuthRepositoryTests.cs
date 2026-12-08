using Microsoft.EntityFrameworkCore;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Core.Persistence;
using RecreateTheWorld.Api.Features.Auth.Repositories;
using RecreateTheWorld.Api.Tests.Integration;

namespace RecreateTheWorld.Api.Tests.Features.Auth.Repositories;

[Trait("Level", "Integration")]
[Trait("Type", "Functional")]
public sealed class AuthRepositoryTests : IClassFixture<PostgresFixture>
{
    private readonly PostgresFixture _fixture;

    public AuthRepositoryTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetByEmailAsync_ExistingNormalizedEmail_ReturnsUser()
    {
        await using var dbContext = CreateDbContext();
        var repository = new AuthRepository(dbContext);
        var user = CreateUser(email: "player-repo-get@example.com");
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        var found = await repository.GetByEmailAsync(
            "player-repo-get@example.com",
            CancellationToken.None
        );

        Assert.NotNull(found);
        Assert.Equal(user.Id, found.Id);
        Assert.Equal("player-repo-get@example.com", found.Email);
    }

    [Fact]
    public async Task GetByEmailAsync_EmailStoredWithDifferentCase_ReturnsUser()
    {
        await using var dbContext = CreateDbContext();
        var repository = new AuthRepository(dbContext);
        var user = CreateUser(email: "MiXeD-Case@Example.com");
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        var found = await repository.GetByEmailAsync(
            "mixed-case@example.com",
            CancellationToken.None
        );

        Assert.NotNull(found);
        Assert.Equal(user.Id, found.Id);
    }

    [Fact]
    public async Task GetByEmailAsync_UnknownEmail_ReturnsNull()
    {
        await using var dbContext = CreateDbContext();
        var repository = new AuthRepository(dbContext);

        var found = await repository.GetByEmailAsync("missing@example.com", CancellationToken.None);

        Assert.Null(found);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingUser_ReturnsUser()
    {
        await using var dbContext = CreateDbContext();
        var repository = new AuthRepository(dbContext);
        var user = CreateUser(email: "player-repo-id@example.com");
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        var found = await repository.GetByIdAsync(user.Id, CancellationToken.None);

        Assert.NotNull(found);
        Assert.Equal(user.Id, found.Id);
        Assert.Equal(user.Email, found.Email);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        await using var dbContext = CreateDbContext();
        var repository = new AuthRepository(dbContext);

        var found = await repository.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(found);
    }

    [Fact]
    public async Task AddAndSaveChangesAsync_NewUser_PersistsUser()
    {
        var user = CreateUser(email: "player-repo-save@example.com");

        await using (var dbContext = CreateDbContext())
        {
            var repository = new AuthRepository(dbContext);

            repository.Add(user);
            await repository.SaveChangesAsync(CancellationToken.None);
        }

        await using var verifyContext = CreateDbContext();
        var saved = await verifyContext.Users.SingleAsync(savedUser => savedUser.Id == user.Id);

        Assert.Equal(user.Username, saved.Username);
        Assert.Equal(user.Email, saved.Email);
        Assert.Equal(user.PasswordHash, saved.PasswordHash);
        Assert.True(saved.IsActive);
    }

    private AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_fixture.ConnectionString)
            .Options;

        return new AppDbContext(options);
    }

    private static User CreateUser(string email) =>
        new()
        {
            Id = Guid.NewGuid(),
            Username = "Player",
            Email = email,
            PasswordHash = "hashed-password",
            IsActive = true,
            CreatedAt = new DateTime(2026, 12, 8, 10, 0, 0, DateTimeKind.Utc),
        };
}
