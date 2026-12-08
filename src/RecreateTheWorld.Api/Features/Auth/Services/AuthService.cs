using Microsoft.EntityFrameworkCore;
using Npgsql;
using RecreateTheWorld.Api.Core.Common.Exceptions;
using RecreateTheWorld.Api.Core.Domain.Entities;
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

    public async Task<AuthTokenResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken
    )
    {
        var normalizedEmail = NormalizeEmail(request.Email);

        if (await _authRepository.GetByEmailAsync(normalizedEmail, cancellationToken) is not null)
        {
            throw ApiException.EmailAlreadyExists();
        }

        var issuedAt = _timeProvider.GetUtcNow();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = normalizedEmail,
            PasswordHash = _passwordHasher.Hash(request.Password),
            IsActive = true,
            CreatedAt = issuedAt.UtcDateTime,
        };

        _authRepository.Add(user);

        try
        {
            await _authRepository.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            // Hai request đăng ký cùng email có thể lọt qua kiểm tra trước, unique index chặn ở DB.
            throw ApiException.EmailAlreadyExists();
        }

        var tokens = _tokenService.CreateTokens(user, issuedAt);

        _logger.LogInformation("Register succeeded for user {UserId}", user.Id);

        return tokens;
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

    private static bool IsUniqueViolation(DbUpdateException exception) =>
        exception.InnerException
            is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
