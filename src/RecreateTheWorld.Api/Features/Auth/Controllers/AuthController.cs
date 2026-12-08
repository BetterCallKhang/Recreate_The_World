using Microsoft.AspNetCore.Mvc;
using RecreateTheWorld.Api.Core.Common.Responses;
using RecreateTheWorld.Api.Features.Auth.DTOs;
using RecreateTheWorld.Api.Features.Auth.Services;
using Swashbuckle.AspNetCore.Annotations;

namespace RecreateTheWorld.Api.Features.Auth.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Tạo tài khoản mới và trả cặp JWT cho người chơi.</summary>
    /// <param name="request">Username, email và mật khẩu đăng ký.</param>
    /// <param name="cancellationToken">Token hủy request.</param>
    /// <response code="201">Đăng ký thành công và trả token.</response>
    /// <response code="400">Dữ liệu gửi lên không hợp lệ hoặc mật khẩu xác nhận không khớp.</response>
    /// <response code="409">Email đã được sử dụng.</response>
    /// <response code="500">Lỗi hệ thống.</response>
    [HttpPost("register")]
    [SwaggerOperation(
        OperationId = "register",
        Tags = new[] { "Auth" },
        Summary = "Đăng ký tài khoản mới và trả JWT cho người chơi."
    )]
    [ProducesResponseType(typeof(AuthTokenResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AuthTokenResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken
    )
    {
        var response = await _authService.RegisterAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    /// <summary>Đăng nhập và trả cặp JWT cho người chơi.</summary>
    /// <param name="request">Email và mật khẩu.</param>
    /// <param name="cancellationToken">Token hủy request.</param>
    /// <response code="200">Đăng nhập thành công.</response>
    /// <response code="400">Dữ liệu gửi lên không hợp lệ.</response>
    /// <response code="401">Sai email hoặc mật khẩu.</response>
    /// <response code="403">Tài khoản bị vô hiệu hóa.</response>
    /// <response code="500">Lỗi hệ thống.</response>
    [HttpPost("login")]
    [SwaggerOperation(
        OperationId = "login",
        Tags = new[] { "Auth" },
        Summary = "Đăng nhập và trả JWT cho người chơi."
    )]
    [ProducesResponseType(typeof(AuthTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AuthTokenResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken
    )
    {
        var response = await _authService.LoginAsync(request, cancellationToken);
        return Ok(response);
    }

    /// <summary>Dùng refresh token còn hiệu lực để lấy access token mới.</summary>
    /// <param name="request">Refresh token đã lưu ở client.</param>
    /// <param name="cancellationToken">Token hủy request.</param>
    /// <response code="200">Refresh thành công; refresh token mới chỉ có khi token cũ gần hết hạn.</response>
    /// <response code="400">Thiếu refresh token hoặc body sai định dạng.</response>
    /// <response code="401">Refresh token sai, hết hạn hoặc không phải loại refresh.</response>
    /// <response code="403">Tài khoản bị vô hiệu hóa.</response>
    /// <response code="500">Lỗi hệ thống.</response>
    [HttpPost("refresh")]
    [SwaggerOperation(
        OperationId = "refreshToken",
        Tags = new[] { "Auth" },
        Summary = "Làm mới access token bằng refresh token."
    )]
    [ProducesResponseType(typeof(RefreshTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RefreshTokenResponse>> Refresh(
        [FromBody] RefreshTokenRequest request,
        CancellationToken cancellationToken
    )
    {
        var response = await _authService.RefreshAsync(request, cancellationToken);
        return Ok(response);
    }
}
