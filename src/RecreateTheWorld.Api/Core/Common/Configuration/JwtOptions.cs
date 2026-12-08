namespace RecreateTheWorld.Api.Core.Common.Configuration;

/// <summary>Cấu hình JWT cho việc cấp và xác thực token.</summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; init; } = string.Empty;

    public string Issuer { get; init; } = string.Empty;

    public string Audience { get; init; } = string.Empty;

    /// <summary>Thời hạn access token, đơn vị phút.</summary>
    public int AccessTokenLifetime { get; init; } = 15;

    /// <summary>Thời hạn refresh token, đơn vị ngày.</summary>
    public int RefreshTokenLifetime { get; init; } = 7;

    /// <summary>
    /// Ngưỡng còn lại của refresh token để cấp mới, đơn vị ngày.
    /// Token còn ít hơn hoặc bằng ngưỡng này sẽ được rotate khi refresh.
    /// </summary>
    public int RefreshTokenRotationThresholdDays { get; init; } = 6;
}
