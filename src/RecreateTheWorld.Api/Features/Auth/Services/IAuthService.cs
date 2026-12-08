using RecreateTheWorld.Api.Features.Auth.DTOs;

namespace RecreateTheWorld.Api.Features.Auth.Services;

public interface IAuthService
{
    Task<AuthTokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

    Task<RefreshTokenResponse> RefreshAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken
    );
}
