using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Features.Auth.DTOs;

namespace RecreateTheWorld.Api.Features.Auth.Services;

public interface ITokenService
{
    AuthTokenResponse CreateTokens(User user, DateTimeOffset issuedAt);

    /// <summary>Xác thực refresh token; trả null nếu sai chữ ký, hết hạn hoặc sai loại.</summary>
    RefreshTokenContext? ValidateRefreshToken(string refreshToken);

    /// <summary>
    /// Cấp access token mới và rotate refresh token khi token hiện tại còn trong ngưỡng cấu hình.
    /// </summary>
    RefreshTokenResponse CreateRefreshedTokens(
        User user,
        DateTimeOffset issuedAt,
        DateTimeOffset refreshTokenExpiresAt
    );
}
