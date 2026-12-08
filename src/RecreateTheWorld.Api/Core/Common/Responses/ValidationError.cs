namespace RecreateTheWorld.Api.Core.Common.Responses;

/// <summary>Một lỗi validation theo field trong ValidationProblemDetails.</summary>
public sealed record ValidationError(string Field, string Code, string Message);
