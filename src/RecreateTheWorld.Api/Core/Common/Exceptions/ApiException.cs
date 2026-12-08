using Microsoft.AspNetCore.Http;
using RecreateTheWorld.Api.Core.Common.Constants;

namespace RecreateTheWorld.Api.Core.Common.Exceptions;

/// <summary>Lỗi nghiệp vụ có chủ đích, được middleware map sang ProblemDetails.</summary>
public sealed class ApiException : Exception
{
    public ApiException(int statusCode, string code, string title, string detail)
        : base(detail)
    {
        StatusCode = statusCode;
        Code = code;
        Title = title;
    }

    public int StatusCode { get; }

    public string Code { get; }

    public string Title { get; }

    public static ApiException EmailAlreadyExists() =>
        new(
            StatusCodes.Status409Conflict,
            ErrorCodes.ResourceConflict,
            "Resource conflict",
            "Email đã được sử dụng."
        );

    public static ApiException InvalidCredentials() =>
        new(
            StatusCodes.Status401Unauthorized,
            ErrorCodes.AuthInvalidCredentials,
            "Invalid credentials",
            "Email hoặc mật khẩu không đúng."
        );

    public static ApiException InvalidRefreshToken() =>
        new(
            StatusCodes.Status401Unauthorized,
            ErrorCodes.AuthInvalidRefreshToken,
            "Invalid refresh token",
            "Refresh token không hợp lệ hoặc đã hết hạn."
        );

    public static ApiException AccountDisabled() =>
        new(
            StatusCodes.Status403Forbidden,
            ErrorCodes.AuthAccountDisabled,
            "Account disabled",
            "Tài khoản đã bị vô hiệu hóa."
        );
}
