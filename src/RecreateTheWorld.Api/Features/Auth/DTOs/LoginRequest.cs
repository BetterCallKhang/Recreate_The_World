using System.ComponentModel.DataAnnotations;

namespace RecreateTheWorld.Api.Features.Auth.DTOs;

/// <summary>Thông tin đăng nhập bằng email và mật khẩu.</summary>
public sealed record LoginRequest
{
    /// <summary>Email tài khoản, không phân biệt hoa thường.</summary>
    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; init; } = string.Empty;

    /// <summary>Mật khẩu dạng plaintext gửi qua HTTPS.</summary>
    [Required]
    [MaxLength(128)]
    public string Password { get; init; } = string.Empty;
}
