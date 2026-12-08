using Microsoft.AspNetCore.Mvc;

namespace RecreateTheWorld.Api.Core.Common.Responses;

/// <summary>
/// Schema ProblemDetails mở rộng dùng cho tài liệu Swagger.
/// Response thật vẫn là ProblemDetails với các extension code, traceId, errors.
/// </summary>
public sealed class ApiProblemDetails : ProblemDetails
{
    public string? Code { get; set; }

    public string? TraceId { get; set; }

    public IReadOnlyList<ValidationError>? Errors { get; set; }
}
