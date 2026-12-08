using System.ComponentModel.DataAnnotations;

namespace RecreateTheWorld.Api.Features.Auth.DTOs;

/// <summary>Thông tin tạo tài khoản mới bằng username, email và mật khẩu.</summary>
public sealed record RegisterRequest
{
    /// <summary>Username chỉ gồm chữ cái, tối thiểu 3 và tối đa 32 ký tự.</summary>
    [Required]
    [RegularExpression(@"^[A-Za-z]{3,32}$")]
    public string Username { get; init; } = string.Empty;

    /// <summary>Email tài khoản, không phân biệt hoa thường.</summary>
    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; init; } = string.Empty;

    /// <summary>Mật khẩu plaintext gửi qua HTTPS, tối thiểu 8 ký tự.</summary>
    [Required]
    [MaxLength(128)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,128}$")]
    public string Password { get; init; } = string.Empty;

    /// <summary>Nhập lại mật khẩu, phải trùng với Password.</summary>
    [Required]
    [Compare(nameof(Password))]
    public string ConfirmPassword { get; init; } = string.Empty;
}
