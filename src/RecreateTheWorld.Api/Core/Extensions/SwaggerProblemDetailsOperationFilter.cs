using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace RecreateTheWorld.Api.Core.Extensions;

/// <summary>
/// Chuẩn hóa content type ProblemDetails và gắn ví dụ lỗi để Swagger UI dễ đọc.
/// </summary>
public sealed class SwaggerProblemDetailsOperationFilter : IOperationFilter
{
    private static readonly string[] ErrorStatusCodes =
    {
        "400",
        "401",
        "403",
        "404",
        "409",
        "422",
        "429",
        "500",
        "503",
    };

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var instance = BuildInstance(context);

        foreach (var statusCode in ErrorStatusCodes)
        {
            if (
                !operation.Responses.TryGetValue(statusCode, out var response)
                || response.Content.Count == 0
            )
            {
                continue;
            }

            var schema = response.Content.Values.First().Schema;

            response.Content.Clear();
            response.Content["application/problem+json"] = new OpenApiMediaType
            {
                Schema = schema,
                Example = CreateErrorExample(statusCode, instance),
            };
        }

        // Thành công trả JSON trực tiếp, bỏ text/plain do content negotiation suy ra.
        foreach (var (statusCode, successResponse) in operation.Responses)
        {
            if (
                statusCode.StartsWith('2')
                && successResponse.Content.TryGetValue("application/json", out var jsonContent)
            )
            {
                successResponse.Content.Clear();
                successResponse.Content["application/json"] = jsonContent;

                if (jsonContent.Schema?.Reference?.Id == "AuthTokenResponse")
                {
                    jsonContent.Example = CreateTokenExample();
                }
                else if (jsonContent.Schema?.Reference?.Id == "RefreshTokenResponse")
                {
                    jsonContent.Example = CreateRefreshTokenExample();
                }
            }
        }
    }

    private static OpenApiObject CreateTokenExample() =>
        new()
        {
            ["accessToken"] = new OpenApiString(
                "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.access-token.signature"
            ),
            ["refreshToken"] = new OpenApiString(
                "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.refresh-token.signature"
            ),
            ["tokenType"] = new OpenApiString("Bearer"),
            ["expiresIn"] = new OpenApiInteger(900),
            ["refreshExpiresIn"] = new OpenApiInteger(604800),
        };

    private static OpenApiObject CreateRefreshTokenExample() =>
        new()
        {
            ["accessToken"] = new OpenApiString(
                "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.access-token.signature"
            ),
            ["tokenType"] = new OpenApiString("Bearer"),
            ["expiresIn"] = new OpenApiInteger(900),
        };

    private static string BuildInstance(OperationFilterContext context)
    {
        var relativePath = context.ApiDescription.RelativePath?.Split('?')[0].Trim('/');
        return string.IsNullOrEmpty(relativePath) ? "/" : $"/{relativePath}";
    }

    private static OpenApiObject CreateErrorExample(string statusCode, string instance)
    {
        var (code, title, detail) = ResolveError(statusCode, instance);

        var example = new OpenApiObject
        {
            ["type"] = new OpenApiString(BuildTypeUri(code)),
            ["title"] = new OpenApiString(title),
            ["status"] = new OpenApiInteger(int.Parse(statusCode)),
            ["code"] = new OpenApiString(code),
            ["detail"] = new OpenApiString(detail),
            ["instance"] = new OpenApiString(instance),
            ["traceId"] = new OpenApiString("0af7651916cd43dd8448eb211c80319c"),
        };

        if (statusCode == "400")
        {
            example["errors"] = new OpenApiArray
            {
                new OpenApiObject
                {
                    ["field"] = new OpenApiString("email"),
                    ["code"] = new OpenApiString("INVALID_FORMAT"),
                    ["message"] = new OpenApiString("Email không hợp lệ."),
                },
            };
        }

        return example;
    }

    private static (string Code, string Title, string Detail) ResolveError(
        string statusCode,
        string instance
    )
    {
        // Endpoint refresh trả lỗi token riêng thay vì lỗi sai mật khẩu của login.
        if (statusCode == "401" && instance.EndsWith("/auth/refresh", StringComparison.Ordinal))
        {
            return (
                "AUTH_INVALID_REFRESH_TOKEN",
                "Invalid refresh token",
                "Refresh token không hợp lệ hoặc đã hết hạn."
            );
        }

        return ResolveError(statusCode);
    }

    private static (string Code, string Title, string Detail) ResolveError(string statusCode) =>
        statusCode switch
        {
            "400" => (
                "VALIDATION_INVALID_REQUEST",
                "Invalid request",
                "Dữ liệu gửi lên không hợp lệ."
            ),
            "401" => (
                "AUTH_INVALID_CREDENTIALS",
                "Invalid credentials",
                "Email hoặc mật khẩu không đúng."
            ),
            "403" => ("AUTH_ACCOUNT_DISABLED", "Account disabled", "Tài khoản đã bị vô hiệu hóa."),
            "404" => ("RESOURCE_NOT_FOUND", "Not found", "Không tìm thấy tài nguyên."),
            "409" => ("RESOURCE_CONFLICT", "Conflict", "Dữ liệu bị xung đột."),
            "422" => (
                "BUSINESS_RULE_VIOLATION",
                "Business rule violation",
                "Vi phạm quy tắc nghiệp vụ."
            ),
            "429" => ("RATE_LIMITED", "Too many requests", "Vượt quá giới hạn request."),
            "500" => ("INTERNAL_ERROR", "Internal server error", "Đã xảy ra lỗi hệ thống."),
            "503" => (
                "SERVICE_UNAVAILABLE",
                "Service unavailable",
                "Dịch vụ tạm thời không khả dụng."
            ),
            _ => ("INTERNAL_ERROR", "Internal server error", "Đã xảy ra lỗi hệ thống."),
        };

    private static string BuildTypeUri(string code) =>
        $"https://api.recreate-the-world.local/errors/{code.ToLowerInvariant().Replace('_', '-')}";
}
