using System.ComponentModel.DataAnnotations;

namespace RecreateTheWorld.Api.Features.Auth.DTOs;

/// <summary>Yêu cầu cấp access token mới từ refresh token còn hiệu lực.</summary>
public sealed record RefreshTokenRequest
{
    /// <summary>JWT refresh token đã lưu ở client.</summary>
    [Required]
    [MinLength(1)]
    [MaxLength(4096)]
    public string RefreshToken { get; init; } = string.Empty;
}
