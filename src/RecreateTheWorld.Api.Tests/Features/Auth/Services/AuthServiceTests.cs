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

    [Fact]
    public async Task Login_ValidActiveUser_NormalizesEmailUpdatesLastLoginAndReturnsTokens()
    {
        var user = CreateUser();
        var repository = new FakeAuthRepository { ExistingUser = user };
        var passwordHasher = new FakePasswordHasher { VerifyResult = true };
        var tokenService = new FakeTokenService();
        var service = CreateService(repository, passwordHasher, tokenService);

        var response = await service.LoginAsync(
            new LoginRequest { Email = "  PLAYER@EXAMPLE.COM ", Password = "Str0ng!Passw0rd" },
            CancellationToken.None
        );

        Assert.Equal("player@example.com", repository.LastQueriedEmail);
        Assert.Equal("Str0ng!Passw0rd", passwordHasher.LastVerifiedPassword);
        Assert.Equal("stored-hash", passwordHasher.LastVerifiedHash);
        Assert.Equal(Now.UtcDateTime, user.LastLoginAt);
        Assert.Equal(1, repository.SaveChangesCallCount);
        Assert.Same(user, tokenService.LastCreateTokensUser);
        Assert.Equal(Now, tokenService.LastCreateTokensIssuedAt);
        Assert.Equal("access-token", response.AccessToken);
        Assert.Equal("refresh-token", response.RefreshToken);
        Assert.Equal("Bearer", response.TokenType);
    }

    [Fact]
    public async Task Login_DistinctAccounts_ReturnsIsolatedTokensForEachUser()
    {
        var tk1 = CreateUser("PlayerOne", "tk1@example.com");
        var tk2 = CreateUser("PlayerTwo", "tk2@example.com");
        var repository = new FakeAuthRepository
        {
            UsersByEmail = new Dictionary<string, User>
            {
                [tk1.Email] = tk1,
                [tk2.Email] = tk2,
            },
        };
        var passwordHasher = new FakePasswordHasher { VerifyResult = true };
        var tokenService = new FakeTokenService { PerUserTokens = true };
        var service = CreateService(repository, passwordHasher, tokenService);

        var res1 = await service.LoginAsync(
            new LoginRequest { Email = tk1.Email, Password = "Str0ng!Passw0rd" },
            CancellationToken.None
        );
        var res2 = await service.LoginAsync(
            new LoginRequest { Email = tk2.Email, Password = "Str0ng!Passw0rd" },
            CancellationToken.None
        );

        Assert.Equal($"access-{tk1.Id}", res1.AccessToken);
        Assert.Equal($"access-{tk2.Id}", res2.AccessToken);
        Assert.NotEqual(res1.AccessToken, res2.AccessToken);
        Assert.Equal(2, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task Login_UnknownEmail_RunsDummyVerifyAndThrowsInvalidCredentials()
    {
        var repository = new FakeAuthRepository { ExistingUser = null };
        var passwordHasher = new FakePasswordHasher { VerifyResult = false };
        var tokenService = new FakeTokenService();
        var service = CreateService(repository, passwordHasher, tokenService);

        var exception = await Assert.ThrowsAsync<ApiException>(
            () =>
                service.LoginAsync(
                    new LoginRequest
                    {
                        Email = "unknown@example.com",
                        Password = "Str0ng!Passw0rd",
                    },
                    CancellationToken.None
                )
        );

        Assert.Equal(401, exception.StatusCode);
        Assert.Equal(ErrorCodes.AuthInvalidCredentials, exception.Code);
        Assert.Equal(1, passwordHasher.VerifyCallCount);
        Assert.Equal(string.Empty, passwordHasher.LastVerifiedHash);
        Assert.Equal(0, repository.SaveChangesCallCount);
        Assert.Equal(0, tokenService.CreateTokensCallCount);
    }

    [Fact]
    public async Task Login_WrongPassword_ThrowsInvalidCredentialsWithoutSaving()
    {
        var repository = new FakeAuthRepository { ExistingUser = CreateUser() };
        var passwordHasher = new FakePasswordHasher { VerifyResult = false };
        var tokenService = new FakeTokenService();
        var service = CreateService(repository, passwordHasher, tokenService);

        var exception = await Assert.ThrowsAsync<ApiException>(
            () =>
                service.LoginAsync(
                    new LoginRequest { Email = "player@example.com", Password = "Wrong!Password" },
                    CancellationToken.None
                )
        );

        Assert.Equal(401, exception.StatusCode);
        Assert.Equal(ErrorCodes.AuthInvalidCredentials, exception.Code);
        Assert.Equal(0, repository.SaveChangesCallCount);
        Assert.Equal(0, tokenService.CreateTokensCallCount);
    }

    [Fact]
    public async Task Login_DisabledAccountWithCorrectPassword_ThrowsAccountDisabled()
    {
        var disabledUser = CreateUser(isActive: false);
        var repository = new FakeAuthRepository { ExistingUser = disabledUser };
        var passwordHasher = new FakePasswordHasher { VerifyResult = true };
        var tokenService = new FakeTokenService();
        var service = CreateService(repository, passwordHasher, tokenService);

        var exception = await Assert.ThrowsAsync<ApiException>(
            () =>
                service.LoginAsync(
                    new LoginRequest
                    {
                        Email = "player@example.com",
                        Password = "Str0ng!Passw0rd",
                    },
                    CancellationToken.None
                )
        );

        Assert.Equal(403, exception.StatusCode);
        Assert.Equal(ErrorCodes.AuthAccountDisabled, exception.Code);
        Assert.Equal(0, repository.SaveChangesCallCount);
        Assert.Equal(0, tokenService.CreateTokensCallCount);
    }

    [Fact]
    public async Task Login_DisabledAccountWithWrongPassword_ThrowsInvalidCredentials()
    {
        var disabledUser = CreateUser(isActive: false);
        var repository = new FakeAuthRepository { ExistingUser = disabledUser };
        var passwordHasher = new FakePasswordHasher { VerifyResult = false };
        var tokenService = new FakeTokenService();
        var service = CreateService(repository, passwordHasher, tokenService);

        var exception = await Assert.ThrowsAsync<ApiException>(
            () =>
                service.LoginAsync(
                    new LoginRequest { Email = "player@example.com", Password = "Wrong!Password" },
                    CancellationToken.None
                )
        );

        Assert.Equal(401, exception.StatusCode);
        Assert.Equal(ErrorCodes.AuthInvalidCredentials, exception.Code);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task Refresh_ValidTokenAboveRotationThreshold_ReturnsAccessTokenOnly()
    {
        var user = CreateUser();
        var expiresAt = Now.AddDays(6).AddHours(1);
        var repository = new FakeAuthRepository { UserById = user };
        var tokenService = new FakeTokenService
        {
            ValidatedRefreshContext = new RefreshTokenContext(user.Id, expiresAt),
            RefreshedResponse = new RefreshTokenResponse
            {
                AccessToken = "new-access-token",
                RefreshToken = null,
                ExpiresIn = 900,
            },
        };
        var service = CreateService(repository, new FakePasswordHasher(), tokenService);

        var response = await service.RefreshAsync(
            new RefreshTokenRequest { RefreshToken = "valid-refresh-token" },
            CancellationToken.None
        );

        Assert.Equal("new-access-token", response.AccessToken);
        Assert.Null(response.RefreshToken);
        Assert.Equal(900, response.ExpiresIn);
        Assert.Equal(1, tokenService.CreateRefreshedTokensCallCount);
        Assert.Equal(expiresAt, tokenService.LastRefreshExpiresAt);
    }

    [Fact]
    public async Task Refresh_ValidTokenWithinRotationThreshold_ReturnsRotatedRefreshToken()
    {
        var user = CreateUser();
        var expiresAt = Now.AddDays(2);
        var repository = new FakeAuthRepository { UserById = user };
        var tokenService = new FakeTokenService
        {
            ValidatedRefreshContext = new RefreshTokenContext(user.Id, expiresAt),
            RefreshedResponse = new RefreshTokenResponse
            {
                AccessToken = "new-access-token",
                RefreshToken = "rotated-refresh-token",
                ExpiresIn = 900,
                RefreshExpiresIn = 604800,
            },
        };
        var service = CreateService(repository, new FakePasswordHasher(), tokenService);

        var response = await service.RefreshAsync(
            new RefreshTokenRequest { RefreshToken = "near-expiry-refresh-token" },
            CancellationToken.None
        );

        Assert.Equal("new-access-token", response.AccessToken);
        Assert.Equal("rotated-refresh-token", response.RefreshToken);
        Assert.Equal(604800, response.RefreshExpiresIn);
    }

    [Fact]
    public async Task Refresh_InvalidToken_ThrowsInvalidRefreshToken()
    {
        var repository = new FakeAuthRepository { UserById = CreateUser() };
        var tokenService = new FakeTokenService { ValidatedRefreshContext = null };
        var service = CreateService(repository, new FakePasswordHasher(), tokenService);

        var exception = await Assert.ThrowsAsync<ApiException>(
            () =>
                service.RefreshAsync(
                    new RefreshTokenRequest { RefreshToken = "invalid-token" },
                    CancellationToken.None
                )
        );

        Assert.Equal(401, exception.StatusCode);
        Assert.Equal(ErrorCodes.AuthInvalidRefreshToken, exception.Code);
        Assert.Equal(0, tokenService.CreateRefreshedTokensCallCount);
    }

    [Fact]
    public async Task Refresh_DeletedUser_ThrowsInvalidRefreshToken()
    {
        var repository = new FakeAuthRepository { UserById = null };
        var tokenService = new FakeTokenService
        {
            ValidatedRefreshContext = new RefreshTokenContext(Guid.NewGuid(), Now.AddDays(5)),
        };
        var service = CreateService(repository, new FakePasswordHasher(), tokenService);

        var exception = await Assert.ThrowsAsync<ApiException>(
            () =>
                service.RefreshAsync(
                    new RefreshTokenRequest { RefreshToken = "valid-token-deleted-user" },
                    CancellationToken.None
                )
        );

        Assert.Equal(401, exception.StatusCode);
        Assert.Equal(ErrorCodes.AuthInvalidRefreshToken, exception.Code);
        Assert.Equal(0, tokenService.CreateRefreshedTokensCallCount);
    }

    [Fact]
    public async Task Refresh_DisabledUser_ThrowsAccountDisabled()
    {
        var disabledUser = CreateUser(isActive: false);
        var repository = new FakeAuthRepository { UserById = disabledUser };
        var tokenService = new FakeTokenService
        {
            ValidatedRefreshContext = new RefreshTokenContext(disabledUser.Id, Now.AddDays(5)),
        };
        var service = CreateService(repository, new FakePasswordHasher(), tokenService);

        var exception = await Assert.ThrowsAsync<ApiException>(
            () =>
                service.RefreshAsync(
                    new RefreshTokenRequest { RefreshToken = "valid-token-disabled-user" },
                    CancellationToken.None
                )
        );

        Assert.Equal(403, exception.StatusCode);
        Assert.Equal(ErrorCodes.AuthAccountDisabled, exception.Code);
        Assert.Equal(0, tokenService.CreateRefreshedTokensCallCount);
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

    private static User CreateUser(
        string username = "player",
        string email = "player@example.com",
        bool isActive = true
    ) =>
        new()
        {
            Id = Guid.NewGuid(),
            Username = username,
            Email = email,
            PasswordHash = "stored-hash",
            IsActive = isActive,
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

        public User? UserById { get; init; }

        public Dictionary<string, User>? UsersByEmail { get; init; }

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
            if (UsersByEmail is not null)
            {
                UsersByEmail.TryGetValue(normalizedEmail, out var matched);
                return Task.FromResult(matched);
            }

            return Task.FromResult(ExistingUser);
        }

        public Task<User?> GetByIdAsync(Guid userId, CancellationToken cancellationToken) =>
            Task.FromResult(UserById);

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

        public bool VerifyResult { get; init; }

        public string? LastHashPassword { get; private set; }

        public string? LastVerifiedPassword { get; private set; }

        public string? LastVerifiedHash { get; private set; }

        public int VerifyCallCount { get; private set; }

        public string Hash(string password)
        {
            LastHashPassword = password;
            return HashResult;
        }

        public bool Verify(string password, string passwordHash)
        {
            VerifyCallCount++;
            LastVerifiedPassword = password;
            LastVerifiedHash = passwordHash;
            return VerifyResult;
        }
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

        public bool PerUserTokens { get; init; }

        public RefreshTokenContext? ValidatedRefreshContext { get; init; }

        public RefreshTokenResponse RefreshedResponse { get; init; } =
            new() { AccessToken = "new-access-token", ExpiresIn = 900 };

        public int CreateTokensCallCount { get; private set; }

        public int CreateRefreshedTokensCallCount { get; private set; }

        public User? LastCreateTokensUser { get; private set; }

        public DateTimeOffset? LastCreateTokensIssuedAt { get; private set; }

        public DateTimeOffset? LastRefreshExpiresAt { get; private set; }

        public AuthTokenResponse CreateTokens(User user, DateTimeOffset issuedAt)
        {
            CreateTokensCallCount++;
            LastCreateTokensUser = user;
            LastCreateTokensIssuedAt = issuedAt;
            if (PerUserTokens)
            {
                return new AuthTokenResponse
                {
                    AccessToken = $"access-{user.Id}",
                    RefreshToken = $"refresh-{user.Id}",
                    TokenType = "Bearer",
                    ExpiresIn = 900,
                    RefreshExpiresIn = 604800,
                };
            }

            return Response;
        }

        public RefreshTokenContext? ValidateRefreshToken(string refreshToken) =>
            ValidatedRefreshContext;

        public RefreshTokenResponse CreateRefreshedTokens(
            User user,
            DateTimeOffset issuedAt,
            DateTimeOffset refreshTokenExpiresAt
        )
        {
            CreateRefreshedTokensCallCount++;
            LastRefreshExpiresAt = refreshTokenExpiresAt;
            return RefreshedResponse;
        }
    }
}
