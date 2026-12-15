using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecreateTheWorld.Api.Core.Common.Constants;
using RecreateTheWorld.Api.Core.Common.Exceptions;
using RecreateTheWorld.Api.Core.Common.Responses;
using RecreateTheWorld.Api.Features.SaveSlots.DTOs;
using RecreateTheWorld.Api.Features.SaveSlots.Services;
using Swashbuckle.AspNetCore.Annotations;

namespace RecreateTheWorld.Api.Features.SaveSlots.Controllers;

[ApiController]
[Authorize]
[Route("api/save-slots")]
public sealed class SaveSlotsController : ControllerBase
{
    private readonly ISaveSlotService _saveSlotService;

    public SaveSlotsController(ISaveSlotService saveSlotService)
    {
        _saveSlotService = saveSlotService;
    }

    [HttpGet("me")]
    [SwaggerOperation(
        OperationId = "getMySaveSlot",
        Tags = new[] { "SaveSlots" },
        Summary = "Lấy nhân vật/save slot hiện tại của tài khoản đang đăng nhập."
    )]
    [ProducesResponseType(typeof(SaveSlotResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SaveSlotResponse>> GetMySave(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out Guid userId))
        {
            throw new ApiException(
                StatusCodes.Status401Unauthorized,
                ErrorCodes.AuthUnauthenticated,
                "Unauthenticated",
                "Token không hợp lệ hoặc không chứa thông tin người dùng."
            );
        }

        SaveSlotResponse? slot = await _saveSlotService.GetCurrentSaveAsync(
            userId,
            cancellationToken
        );
        if (slot is null)
        {
            throw new ApiException(
                StatusCodes.Status404NotFound,
                ErrorCodes.ResourceNotFound,
                "Save slot not found",
                "Tài khoản hiện chưa có nhân vật hoặc save slot nào."
            );
        }

        return Ok(slot);
    }

    [HttpPost("me")]
    [SwaggerOperation(
        OperationId = "createMySaveSlot",
        Tags = new[] { "SaveSlots" },
        Summary = "Tạo hoặc cập nhật nhân vật/save slot cho tài khoản đang đăng nhập."
    )]
    [ProducesResponseType(typeof(SaveSlotResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SaveSlotResponse>> CreateMySave(
        [FromBody] CreateSaveSlotRequest request,
        CancellationToken cancellationToken
    )
    {
        if (!TryGetUserId(out Guid userId))
        {
            throw new ApiException(
                StatusCodes.Status401Unauthorized,
                ErrorCodes.AuthUnauthenticated,
                "Unauthenticated",
                "Token không hợp lệ hoặc không chứa thông tin người dùng."
            );
        }

        SaveSlotResponse response = await _saveSlotService.CreateOrUpdateSaveAsync(
            userId,
            request,
            cancellationToken
        );
        return StatusCode(StatusCodes.Status201Created, response);
    }

    private bool TryGetUserId(out Guid userId)
    {
        string? rawId =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(rawId, out userId);
    }
}
