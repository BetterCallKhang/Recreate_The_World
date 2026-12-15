namespace RecreateTheWorld.Api.Core.Common.Constants;

/// <summary>Mã lỗi nghiệp vụ dùng trong ProblemDetails theo RFC 9457.</summary>
public static class ErrorCodes
{
    public const string ValidationInvalidRequest = "VALIDATION_INVALID_REQUEST";

    public const string ResourceNotFound = "RESOURCE_NOT_FOUND";

    public const string ResourceConflict = "RESOURCE_CONFLICT";

    public const string AuthUnauthenticated = "AUTH_UNAUTHENTICATED";

    public const string AuthInvalidCredentials = "AUTH_INVALID_CREDENTIALS";

    public const string AuthInvalidRefreshToken = "AUTH_INVALID_REFRESH_TOKEN";

    public const string AuthAccountDisabled = "AUTH_ACCOUNT_DISABLED";

    public const string InternalError = "INTERNAL_ERROR";
}
