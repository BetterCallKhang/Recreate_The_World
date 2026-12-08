using RecreateTheWorld.Api.Core.Common.Exceptions;
using RecreateTheWorld.Api.Features.Auth.DTOs;
using RecreateTheWorld.Api.Features.Auth.Repositories;

namespace RecreateTheWorld.Api.Features.Auth.Services;

public sealed class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IAuthRepository authRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        TimeProvider timeProvider,
        ILogger<AuthService> logger
    )
    {
        _authRepository = authRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<AuthTokenResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken
    )
    {
        var normalizedEmail = NormalizeEmail(request.Email);
        var user = await _authRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user is null)
        {
            // Vẫn chạy bcrypt với hash giả để thời gian phản hồi không tiết lộ email có tồn tại.
            _passwordHasher.Verify(request.Password, string.Empty);
            throw ApiException.InvalidCredentials();
        }

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw ApiException.InvalidCredentials();
        }

        // Chỉ báo tài khoản bị khóa sau khi mật khẩu đúng để không lộ email đã đăng ký.
        if (!user.IsActive)
        {
            throw ApiException.AccountDisabled();
        }

        var issuedAt = _timeProvider.GetUtcNow();
        user.LastLoginAt = issuedAt.UtcDateTime;
        await _authRepository.SaveChangesAsync(cancellationToken);

        var tokens = _tokenService.CreateTokens(user, issuedAt);

        _logger.LogInformation("Login succeeded for user {UserId}", user.Id);

        return tokens;
    }

    public async Task<RefreshTokenResponse> RefreshAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken
    )
    {
        var context = _tokenService.ValidateRefreshToken(request.RefreshToken);
        if (context is null)
        {
            throw ApiException.InvalidRefreshToken();
        }

        var user = await _authRepository.GetByIdAsync(context.UserId, cancellationToken);

        // Không tiết lộ tài khoản có tồn tại hay không khi token hợp lệ nhưng user đã bị xóa.
        if (user is null)
        {
            throw ApiException.InvalidRefreshToken();
        }

        if (!user.IsActive)
        {
            throw ApiException.AccountDisabled();
        }

        var issuedAt = _timeProvider.GetUtcNow();
        var tokens = _tokenService.CreateRefreshedTokens(user, issuedAt, context.ExpiresAt);

        _logger.LogInformation("Refresh token succeeded for user {UserId}", user.Id);

        return tokens;
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
