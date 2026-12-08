using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using RecreateTheWorld.Api.Core.Common.Constants;
using RecreateTheWorld.Api.Core.Common.Exceptions;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Features.Auth.DTOs;
using RecreateTheWorld.Api.Features.Auth.Repositories;
using RecreateTheWorld.Api.Features.Auth.Services;

namespace RecreateTheWorld.Api.Tests.Features.Auth.Services;

[Trait("Level", "Unit")]
[Trait("Type", "Functional")]
public sealed class AuthServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 8, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Register_ValidRequest_NormalizesEmailCreatesUserAndReturnsTokens()
    {
        var repository = new FakeAuthRepository();
        var passwordHasher = new FakePasswordHasher { HashResult = "hashed-password" };
        var tokenService = new FakeTokenService();
        var service = CreateService(repository, passwordHasher, tokenService);

        var response = await service.RegisterAsync(
            new RegisterRequest
            {
                Username = "Player",
                Email = "  PLAYER@example.com ",
                Password = "Str0ng!Passw0rd",
                ConfirmPassword = "Str0ng!Passw0rd",
            },
            CancellationToken.None
        );

        Assert.Equal("player@example.com", repository.LastQueriedEmail);
        Assert.Equal("Str0ng!Passw0rd", passwordHasher.LastHashPassword);

        Assert.NotNull(repository.AddedUser);
        Assert.NotEqual(Guid.Empty, repository.AddedUser.Id);
        Assert.Equal("Player", repository.AddedUser.Username);
        Assert.Equal("player@example.com", repository.AddedUser.Email);
        Assert.Equal("hashed-password", repository.AddedUser.PasswordHash);
        Assert.True(repository.AddedUser.IsActive);
        Assert.Equal(Now.UtcDateTime, repository.AddedUser.CreatedAt);

        Assert.Equal(1, repository.SaveChangesCallCount);
        Assert.Same(repository.AddedUser, tokenService.LastCreateTokensUser);
        Assert.Equal(Now, tokenService.LastCreateTokensIssuedAt);

        Assert.Equal("access-token", response.AccessToken);
        Assert.Equal("refresh-token", response.RefreshToken);
        Assert.Equal("Bearer", response.TokenType);
        Assert.Equal(900, response.ExpiresIn);
        Assert.Equal(604800, response.RefreshExpiresIn);
    }

    [Fact]
    public async Task Register_EmailAlreadyExists_ThrowsEmailAlreadyExists()
    {
        var repository = new FakeAuthRepository { ExistingUser = CreateUser() };
        var passwordHasher = new FakePasswordHasher();
        var tokenService = new FakeTokenService();
        var service = CreateService(repository, passwordHasher, tokenService);

        var exception = await Assert.ThrowsAsync<ApiException>(
            () =>
                service.RegisterAsync(
                    new RegisterRequest
                    {
                        Username = "Player",
                        Email = "  PLAYER@example.com ",
                        Password = "Str0ng!Passw0rd",
                        ConfirmPassword = "Str0ng!Passw0rd",
                    },
                    CancellationToken.None
                )
        );

        Assert.Equal(409, exception.StatusCode);
        Assert.Equal(ErrorCodes.ResourceConflict, exception.Code);
        Assert.Null(repository.AddedUser);
        Assert.Equal(0, repository.SaveChangesCallCount);
        Assert.Equal(0, tokenService.CreateTokensCallCount);
    }

    [Fact]
    public async Task Register_SaveChangesUniqueViolation_ThrowsEmailAlreadyExists()
    {
        var repository = new FakeAuthRepository
        {
            SaveChangesException = new DbUpdateException(
                "duplicate",
                new PostgresException(
                    "duplicate",
                    "ERROR",
                    "ERROR",
                    PostgresErrorCodes.UniqueViolation
                )
            ),
        };
        var service = CreateService(repository, new FakePasswordHasher(), new FakeTokenService());

        var exception = await Assert.ThrowsAsync<ApiException>(
            () =>
                service.RegisterAsync(
                    new RegisterRequest
                    {
                        Username = "Player",
                        Email = "player@example.com",
                        Password = "Str0ng!Passw0rd",
                        ConfirmPassword = "Str0ng!Passw0rd",
                    },
                    CancellationToken.None
                )
        );

        Assert.Equal(409, exception.StatusCode);
        Assert.Equal(ErrorCodes.ResourceConflict, exception.Code);
    }

    [Fact]
    public async Task Register_SaveChangesNonUniqueDbUpdateException_Rethrows()
    {
        var dbException = new DbUpdateException(
            "db error",
            new InvalidOperationException("other db error")
        );
        var repository = new FakeAuthRepository { SaveChangesException = dbException };
        var service = CreateService(repository, new FakePasswordHasher(), new FakeTokenService());

        var thrown = await Assert.ThrowsAsync<DbUpdateException>(
            () =>
                service.RegisterAsync(
                    new RegisterRequest
                    {
                        Username = "Player",
                        Email = "player@example.com",
                        Password = "Str0ng!Passw0rd",
                        ConfirmPassword = "Str0ng!Passw0rd",
                    },
                    CancellationToken.None
                )
        );

        Assert.Same(dbException, thrown);
    }

    private static AuthService CreateService(
        FakeAuthRepository repository,
        FakePasswordHasher passwordHasher,
        FakeTokenService tokenService
    ) =>
        new(
            repository,
            passwordHasher,
            tokenService,
            new FixedTimeProvider(Now),
            NullLogger<AuthService>.Instance
        );

    private static User CreateUser() =>
        new()
        {
            Id = Guid.NewGuid(),
            Username = "player",
            Email = "player@example.com",
            PasswordHash = "stored-hash",
            IsActive = true,
            CreatedAt = Now.UtcDateTime,
        };

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _now;

        public FixedTimeProvider(DateTimeOffset now)
        {
            _now = now;
        }

        public override DateTimeOffset GetUtcNow() => _now;
    }

    private sealed class FakeAuthRepository : IAuthRepository
    {
        public User? ExistingUser { get; init; }

        public DbUpdateException? SaveChangesException { get; init; }

        public string? LastQueriedEmail { get; private set; }

        public User? AddedUser { get; private set; }

        public int SaveChangesCallCount { get; private set; }

        public Task<User?> GetByEmailAsync(
            string normalizedEmail,
            CancellationToken cancellationToken
        )
        {
            LastQueriedEmail = normalizedEmail;
            return Task.FromResult(ExistingUser);
        }

        public Task<User?> GetByIdAsync(Guid userId, CancellationToken cancellationToken) =>
            Task.FromResult<User?>(null);

        public void Add(User user)
        {
            AddedUser = user;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            SaveChangesCallCount++;
            if (SaveChangesException is not null)
            {
                throw SaveChangesException;
            }

            return Task.CompletedTask;
        }
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string HashResult { get; init; } = "hashed-password";

        public string? LastHashPassword { get; private set; }

        public string Hash(string password)
        {
            LastHashPassword = password;
            return HashResult;
        }

        public bool Verify(string password, string passwordHash) => false;
    }

    private sealed class FakeTokenService : ITokenService
    {
        public AuthTokenResponse Response { get; } =
            new()
            {
                AccessToken = "access-token",
                RefreshToken = "refresh-token",
                TokenType = "Bearer",
                ExpiresIn = 900,
                RefreshExpiresIn = 604800,
            };

        public int CreateTokensCallCount { get; private set; }

        public User? LastCreateTokensUser { get; private set; }

        public DateTimeOffset? LastCreateTokensIssuedAt { get; private set; }

        public AuthTokenResponse CreateTokens(User user, DateTimeOffset issuedAt)
        {
            CreateTokensCallCount++;
            LastCreateTokensUser = user;
            LastCreateTokensIssuedAt = issuedAt;
            return Response;
        }

        public RefreshTokenContext? ValidateRefreshToken(string refreshToken) => null;

        public RefreshTokenResponse CreateRefreshedTokens(
            User user,
            DateTimeOffset issuedAt,
            DateTimeOffset refreshTokenExpiresAt
        ) => new() { AccessToken = "new-access-token", ExpiresIn = 900 };
    }
}
