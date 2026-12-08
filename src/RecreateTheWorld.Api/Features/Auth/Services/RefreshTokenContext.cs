namespace RecreateTheWorld.Api.Features.Auth.Services;

/// <summary>Thông tin lấy được từ refresh token đã xác thực.</summary>
public sealed record RefreshTokenContext(Guid UserId, DateTimeOffset ExpiresAt);
