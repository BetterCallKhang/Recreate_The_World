using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RecreateTheWorld.Api.Core.Common.Responses;

/// <summary>Tạo ProblemDetails thống nhất cho lỗi RFC 9457.</summary>
public static class ProblemDetailsBuilder
{
    public static ProblemDetails Create(
        HttpContext httpContext,
        int statusCode,
        string code,
        string title,
        string detail
    )
    {
        var problem = new ProblemDetails
        {
            Type = BuildTypeUri(code),
            Title = title,
            Status = statusCode,
            Detail = detail,
            Instance = httpContext.Request.Path,
        };

        problem.Extensions["code"] = code;
        problem.Extensions["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        return problem;
    }

    private static string BuildTypeUri(string code) =>
        $"https://api.recreate-the-world.local/errors/{code.ToLowerInvariant().Replace('_', '-')}";
}
