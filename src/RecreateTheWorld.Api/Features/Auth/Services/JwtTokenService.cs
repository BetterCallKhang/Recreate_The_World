using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RecreateTheWorld.Api.Core.Common.Configuration;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Features.Auth.DTOs;

namespace RecreateTheWorld.Api.Features.Auth.Services;

public sealed class JwtTokenService : ITokenService
{
    private const string AccessTokenType = "access";
    private const string RefreshTokenType = "refresh";

    private readonly JwtOptions _options;
    private readonly SigningCredentials _signingCredentials;
    private readonly TokenValidationParameters _validationParameters;
    private readonly JwtSecurityTokenHandler _tokenHandler;

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));
        _signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        _validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = _options.Issuer,
            ValidAudience = _options.Audience,
            IssuerSigningKey = signingKey,
            // Contract yêu cầu refresh token hết hạn đúng thời điểm, không nới clock skew.
            ClockSkew = TimeSpan.Zero,
        };
        // Giữ nguyên tên claim gốc (sub, exp...) thay vì map sang ClaimTypes của .NET.
        _tokenHandler = new JwtSecurityTokenHandler { MapInboundClaims = false };
    }

    public AuthTokenResponse CreateTokens(User user, DateTimeOffset issuedAt)
    {
        var accessExpiresAt = issuedAt.AddMinutes(_options.AccessTokenLifetime);
        var refreshExpiresAt = issuedAt.AddDays(_options.RefreshTokenLifetime);

        var accessToken = CreateToken(
            user,
            AccessTokenType,
            issuedAt.UtcDateTime,
            accessExpiresAt.UtcDateTime
        );
        var refreshToken = CreateToken(
            user,
            RefreshTokenType,
            issuedAt.UtcDateTime,
            refreshExpiresAt.UtcDateTime
        );

        return new AuthTokenResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            TokenType = "Bearer",
            ExpiresIn = _options.AccessTokenLifetime * 60,
            RefreshExpiresIn = _options.RefreshTokenLifetime * 24 * 60 * 60,
        };
    }

    public RefreshTokenContext? ValidateRefreshToken(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return null;
        }

        try
        {
            var principal = _tokenHandler.ValidateToken(
                refreshToken,
                _validationParameters,
                out var validatedToken
            );

            // Access token dùng chung key/issuer nên phải chặn theo token_type.
            var tokenType = principal.FindFirst("token_type")?.Value;
            if (!string.Equals(tokenType, RefreshTokenType, StringComparison.Ordinal))
            {
                return null;
            }

            var subject = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            if (!Guid.TryParse(subject, out var userId))
            {
                return null;
            }

            if (validatedToken is not JwtSecurityToken jwtToken)
            {
                return null;
            }

            return new RefreshTokenContext(
                userId,
                new DateTimeOffset(jwtToken.ValidTo, TimeSpan.Zero)
            );
        }
        catch (Exception exception) when (exception is SecurityTokenException or ArgumentException)
        {
            return null;
        }
    }

    public RefreshTokenResponse CreateRefreshedTokens(
        User user,
        DateTimeOffset issuedAt,
        DateTimeOffset refreshTokenExpiresAt
    )
    {
        var accessToken = CreateToken(
            user,
            AccessTokenType,
            issuedAt.UtcDateTime,
            issuedAt.AddMinutes(_options.AccessTokenLifetime).UtcDateTime
        );

        var remainingLifetime = refreshTokenExpiresAt - issuedAt;
        var shouldRotate =
            remainingLifetime <= TimeSpan.FromDays(_options.RefreshTokenRotationThresholdDays);

        if (!shouldRotate)
        {
            return new RefreshTokenResponse
            {
                AccessToken = accessToken,
                ExpiresIn = _options.AccessTokenLifetime * 60,
            };
        }

        var newRefreshToken = CreateToken(
            user,
            RefreshTokenType,
            issuedAt.UtcDateTime,
            issuedAt.AddDays(_options.RefreshTokenLifetime).UtcDateTime
        );

        return new RefreshTokenResponse
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken,
            ExpiresIn = _options.AccessTokenLifetime * 60,
            RefreshExpiresIn = _options.RefreshTokenLifetime * 24 * 60 * 60,
        };
    }

    private string CreateToken(User user, string tokenType, DateTime notBefore, DateTime expiresAt)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("username", user.Username),
            new("token_type", tokenType),
        };

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: notBefore,
            expires: expiresAt,
            signingCredentials: _signingCredentials
        );

        return _tokenHandler.WriteToken(token);
    }
}
