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

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));
        _signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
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

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
