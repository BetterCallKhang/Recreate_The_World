using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RecreateTheWorld.Api.Core.Common.Configuration;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Features.Auth.Services;

namespace RecreateTheWorld.Api.Tests.Features.Auth.Services;

[Trait("Level", "Unit")]
[Trait("Type", "Security")]
public sealed class JwtTokenServiceTests
{
    private const string SigningKey = "test-super-secret-signing-key-at-least-32-chars!";
    private const string Issuer = "recreate-the-world-test-issuer";
    private const string Audience = "recreate-the-world-test-audience";

    [Fact]
    public void CreateTokens_ValidUser_EmbedsExpectedClaimsAndLifetimes()
    {
        var service = CreateService();
        var user = CreateUser("Raito", "raito@example.com");
        var issuedAt = DateTimeOffset.UtcNow;

        var response = service.CreateTokens(user, issuedAt);

        Assert.Equal("Bearer", response.TokenType);
        Assert.Equal(900, response.ExpiresIn);
        Assert.Equal(604800, response.RefreshExpiresIn);

        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var accessJwt = handler.ReadJwtToken(response.AccessToken);
        var refreshJwt = handler.ReadJwtToken(response.RefreshToken);

        Assert.Equal(user.Id.ToString(), accessJwt.Subject);
        Assert.Equal("access", accessJwt.Claims.First(c => c.Type == "token_type").Value);
        Assert.Equal("Raito", accessJwt.Claims.First(c => c.Type == "username").Value);
        Assert.Equal("raito@example.com", accessJwt.Claims.First(c => c.Type == "email").Value);

        Assert.Equal(user.Id.ToString(), refreshJwt.Subject);
        Assert.Equal("refresh", refreshJwt.Claims.First(c => c.Type == "token_type").Value);
    }

    [Fact]
    public void ValidateRefreshToken_DistinctUsers_ReturnsDistinctUserIds()
    {
        var service = CreateService();
        var now = DateTimeOffset.UtcNow;
        var tk1 = CreateUser("PlayerOne", "tk1@example.com");
        var tk2 = CreateUser("PlayerTwo", "tk2@example.com");

        var tokens1 = service.CreateTokens(tk1, now);
        var tokens2 = service.CreateTokens(tk2, now);

        var ctx1 = service.ValidateRefreshToken(tokens1.RefreshToken);
        var ctx2 = service.ValidateRefreshToken(tokens2.RefreshToken);

        Assert.NotNull(ctx1);
        Assert.NotNull(ctx2);
        Assert.Equal(tk1.Id, ctx1.UserId);
        Assert.Equal(tk2.Id, ctx2.UserId);
        Assert.NotEqual(ctx1.UserId, ctx2.UserId);
    }

    [Fact]
    public void ValidateRefreshToken_AlmostExpired_ReturnsContext()
    {
        var service = CreateService();
        var userId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var token = BuildCustomToken(
            userId.ToString(),
            "refresh",
            now.AddMinutes(-5).UtcDateTime,
            now.AddSeconds(5).UtcDateTime
        );

        var context = service.ValidateRefreshToken(token);

        Assert.NotNull(context);
        Assert.Equal(userId, context.UserId);
    }

    [Fact]
    public void ValidateRefreshToken_ExpiredWithZeroClockSkew_ReturnsNull()
    {
        var service = CreateService();
        var now = DateTimeOffset.UtcNow;
        var token = BuildCustomToken(
            Guid.NewGuid().ToString(),
            "refresh",
            now.AddMinutes(-10).UtcDateTime,
            now.AddSeconds(-1).UtcDateTime
        );

        var context = service.ValidateRefreshToken(token);

        Assert.Null(context);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-a-valid-jwt")]
    public void ValidateRefreshToken_EmptyOrMalformed_ReturnsNull(string rawToken)
    {
        var service = CreateService();

        var context = service.ValidateRefreshToken(rawToken);

        Assert.Null(context);
    }

    [Fact]
    public void ValidateRefreshToken_AccessTokenPassed_ReturnsNull()
    {
        var service = CreateService();
        var user = CreateUser("Player", "player@example.com");
        var tokens = service.CreateTokens(user, DateTimeOffset.UtcNow);

        var context = service.ValidateRefreshToken(tokens.AccessToken);

        Assert.Null(context);
    }

    [Fact]
    public void ValidateRefreshToken_WrongSigningKeyOrIssuer_ReturnsNull()
    {
        var service = CreateService();
        var now = DateTimeOffset.UtcNow;
        var wrongKeyToken = BuildCustomToken(
            Guid.NewGuid().ToString(),
            "refresh",
            now.AddMinutes(-1).UtcDateTime,
            now.AddDays(7).UtcDateTime,
            signingKey: "another-completely-different-signing-key-32-chars!"
        );
        var wrongIssuerToken = BuildCustomToken(
            Guid.NewGuid().ToString(),
            "refresh",
            now.AddMinutes(-1).UtcDateTime,
            now.AddDays(7).UtcDateTime,
            issuer: "wrong-issuer"
        );

        Assert.Null(service.ValidateRefreshToken(wrongKeyToken));
        Assert.Null(service.ValidateRefreshToken(wrongIssuerToken));
    }

    [Fact]
    public void ValidateRefreshToken_NonGuidSubject_ReturnsNull()
    {
        var service = CreateService();
        var now = DateTimeOffset.UtcNow;
        var token = BuildCustomToken(
            "abc-not-a-guid",
            "refresh",
            now.AddMinutes(-1).UtcDateTime,
            now.AddDays(7).UtcDateTime
        );

        var context = service.ValidateRefreshToken(token);

        Assert.Null(context);
    }

    [Fact]
    public void CreateRefreshedTokens_RemainingAboveThreshold_ReturnsAccessTokenOnly()
    {
        var service = CreateService();
        var user = CreateUser("Player", "player@example.com");
        var issuedAt = new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero);
        var refreshExpiresAt = issuedAt.AddDays(6).AddSeconds(1);

        var response = service.CreateRefreshedTokens(user, issuedAt, refreshExpiresAt);

        Assert.False(string.IsNullOrWhiteSpace(response.AccessToken));
        Assert.Equal(900, response.ExpiresIn);
        Assert.Null(response.RefreshToken);
        Assert.Null(response.RefreshExpiresIn);
    }

    [Theory]
    [InlineData(6)]
    [InlineData(2)]
    public void CreateRefreshedTokens_RemainingAtOrBelowThreshold_RotatesRefreshToken(
        int remainingDays
    )
    {
        var service = CreateService();
        var user = CreateUser("Player", "player@example.com");
        var issuedAt = new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero);
        var refreshExpiresAt = issuedAt.AddDays(remainingDays);

        var response = service.CreateRefreshedTokens(user, issuedAt, refreshExpiresAt);

        Assert.False(string.IsNullOrWhiteSpace(response.AccessToken));
        Assert.Equal(900, response.ExpiresIn);
        Assert.False(string.IsNullOrWhiteSpace(response.RefreshToken));
        Assert.Equal(604800, response.RefreshExpiresIn);
    }

    private static JwtTokenService CreateService() =>
        new(
            Options.Create(
                new JwtOptions
                {
                    Key = SigningKey,
                    Issuer = Issuer,
                    Audience = Audience,
                    AccessTokenLifetime = 15,
                    RefreshTokenLifetime = 7,
                    RefreshTokenRotationThresholdDays = 6,
                }
            )
        );

    private static User CreateUser(string username, string email) =>
        new()
        {
            Id = Guid.NewGuid(),
            Username = username,
            Email = email,
            PasswordHash = "stored-hash",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        };

    private static string BuildCustomToken(
        string subject,
        string tokenType,
        DateTime notBefore,
        DateTime expiresAt,
        string signingKey = SigningKey,
        string issuer = Issuer
    )
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, subject),
            new(JwtRegisteredClaimNames.Email, "player@example.com"),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("username", "Player"),
            new("token_type", tokenType),
        };
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: Audience,
            claims: claims,
            notBefore: notBefore,
            expires: expiresAt,
            signingCredentials: credentials
        );
        return new JwtSecurityTokenHandler { MapInboundClaims = false }.WriteToken(token);
    }
}
