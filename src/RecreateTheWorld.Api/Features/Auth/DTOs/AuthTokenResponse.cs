namespace RecreateTheWorld.Api.Features.Auth.DTOs;

/// <summary>Cặp token trả về sau khi đăng nhập thành công.</summary>
public sealed record AuthTokenResponse
{
    /// <summary>JWT access token dùng cho header Authorization.</summary>
    public required string AccessToken { get; init; }

    /// <summary>JWT refresh token dùng để lấy access token mới.</summary>
    public required string RefreshToken { get; init; }

    /// <summary>Loại token, luôn là Bearer.</summary>
    public string TokenType { get; init; } = "Bearer";

    /// <summary>Thời hạn access token tính bằng giây.</summary>
    public required int ExpiresIn { get; init; }

    /// <summary>Thời hạn refresh token tính bằng giây.</summary>
    public required int RefreshExpiresIn { get; init; }
}
