using System.Text.Json.Serialization;

namespace RecreateTheWorld.Api.Features.Auth.DTOs;

/// <summary>Token mới sau khi refresh; refresh token chỉ có khi bị rotate.</summary>
public sealed record RefreshTokenResponse
{
    /// <summary>JWT access token mới dùng cho header Authorization.</summary>
    public required string AccessToken { get; init; }

    /// <summary>
    /// JWT refresh token mới, chỉ có khi token cũ đã gần hết hạn.
    /// Khi vắng mặt, client giữ nguyên refresh token đang lưu.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RefreshToken { get; init; }

    /// <summary>Loại token, luôn là Bearer.</summary>
    public string TokenType { get; init; } = "Bearer";

    /// <summary>Thời hạn access token tính bằng giây.</summary>
    public required int ExpiresIn { get; init; }

    /// <summary>Thời hạn refresh token mới tính bằng giây, chỉ có khi rotate.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RefreshExpiresIn { get; init; }
}
