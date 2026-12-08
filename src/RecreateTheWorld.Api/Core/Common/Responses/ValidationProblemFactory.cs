using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RecreateTheWorld.Api.Core.Common.Constants;

namespace RecreateTheWorld.Api.Core.Common.Responses;

/// <summary>Tạo lỗi 400 với mảng errors[] theo contract thay cho dictionary mặc định.</summary>
public static class ValidationProblemFactory
{
    private const string RequiredErrorCode = "REQUIRED";
    private const string InvalidFormatErrorCode = "INVALID_FORMAT";

    public static ProblemDetails Create(HttpContext httpContext, ModelStateDictionary modelState)
    {
        var problem = ProblemDetailsBuilder.Create(
            httpContext,
            StatusCodes.Status400BadRequest,
            ErrorCodes.ValidationInvalidRequest,
            "Invalid request",
            "Dữ liệu gửi lên không hợp lệ."
        );

        var errors = modelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .SelectMany(entry =>
                entry.Value!.Errors.Select(error => new ValidationError(
                    ToCamelCase(entry.Key),
                    ResolveCode(entry.Value, error),
                    string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? "Giá trị không hợp lệ."
                        : error.ErrorMessage
                ))
            )
            .ToList();

        problem.Extensions["errors"] = errors;

        return problem;
    }

    private static string ResolveCode(ModelStateEntry entry, ModelError error)
    {
        if (error.Exception is not null)
        {
            return InvalidFormatErrorCode;
        }

        if (
            string.IsNullOrWhiteSpace(entry.AttemptedValue)
            && error.ErrorMessage.Contains("required", StringComparison.OrdinalIgnoreCase)
        )
        {
            return RequiredErrorCode;
        }

        return InvalidFormatErrorCode;
    }

    private static string ToCamelCase(string key) => JsonNamingPolicy.CamelCase.ConvertName(key);
}
