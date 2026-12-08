using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RecreateTheWorld.Api.Core.Common.Constants;
using RecreateTheWorld.Api.Core.Common.Exceptions;
using RecreateTheWorld.Api.Core.Common.Responses;

namespace RecreateTheWorld.Api.Core.Middleware;

/// <summary>Chuyển exception thành ProblemDetails và không lộ chi tiết nội bộ.</summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger
    )
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (ApiException exception)
        {
            await WriteProblemAsync(
                httpContext,
                exception.StatusCode,
                exception.Code,
                exception.Title,
                exception.Message
            );
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Unhandled exception for {Method} {Path}",
                httpContext.Request.Method,
                httpContext.Request.Path
            );

            await WriteProblemAsync(
                httpContext,
                StatusCodes.Status500InternalServerError,
                ErrorCodes.InternalError,
                "Internal server error",
                "Đã xảy ra lỗi hệ thống."
            );
        }
    }

    private static async Task WriteProblemAsync(
        HttpContext httpContext,
        int statusCode,
        string code,
        string title,
        string detail
    )
    {
        if (httpContext.Response.HasStarted)
        {
            return;
        }

        ProblemDetails problem = ProblemDetailsBuilder.Create(
            httpContext,
            statusCode,
            code,
            title,
            detail
        );

        httpContext.Response.Clear();
        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problem,
            options: (JsonSerializerOptions?)null,
            contentType: "application/problem+json",
            cancellationToken: httpContext.RequestAborted
        );
    }
}
