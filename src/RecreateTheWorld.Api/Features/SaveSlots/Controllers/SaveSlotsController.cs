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

    [HttpGet]
    [SwaggerOperation(
        OperationId = "listMySaveSlots",
        Tags = new[] { "SaveSlots" },
        Summary = "Lấy danh sách tất cả save slot (save_slot + player_saves + player_characters) của tài khoản hiện tại."
    )]
    [ProducesResponseType(typeof(IReadOnlyList<SaveSlotResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<SaveSlotResponse>>> GetAllMySaves(
        CancellationToken cancellationToken
    )
    {
        Guid userId = RequireUserId();
        IReadOnlyList<SaveSlotResponse> slots = await _saveSlotService.GetAllSavesAsync(
            userId,
            cancellationToken
        );
        return Ok(slots);
    }

    [HttpGet("me")]
    [SwaggerOperation(
        OperationId = "getMySaveSlot",
        Tags = new[] { "SaveSlots" },
        Summary = "Lấy nhân vật/save slot gần nhất của tài khoản đang đăng nhập."
    )]
    [ProducesResponseType(typeof(SaveSlotResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SaveSlotResponse>> GetMySave(CancellationToken cancellationToken)
    {
        Guid userId = RequireUserId();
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
        Summary = "Tạo mới hoặc ghi đè save slot theo cấu trúc mới (save_slot -> player_saves -> player_characters)."
    )]
    [ProducesResponseType(typeof(SaveSlotResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SaveSlotResponse>> CreateOrUpdateMySave(
        [FromBody] CreateSaveSlotRequest request,
        CancellationToken cancellationToken
    )
    {
        Guid userId = RequireUserId();
        SaveSlotResponse saved = await _saveSlotService.CreateOrUpdateSaveAsync(
            userId,
            request,
            cancellationToken
        );
        return StatusCode(StatusCodes.Status201Created, saved);
    }

    [HttpDelete("{slotId:guid}")]
    [SwaggerOperation(
        OperationId = "deleteMySaveSlot",
        Tags = new[] { "SaveSlots" },
        Summary = "Xóa save slot (cascade player_saves và player_characters) của tài khoản hiện tại."
    )]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteMySave(
        [FromRoute] Guid slotId,
        CancellationToken cancellationToken
    )
    {
        Guid userId = RequireUserId();
        bool deleted = await _saveSlotService.DeleteSaveAsync(userId, slotId, cancellationToken);
        if (!deleted)
        {
            throw new ApiException(
                StatusCodes.Status404NotFound,
                ErrorCodes.ResourceNotFound,
                "Save slot not found",
                $"Không tìm thấy save slot '{slotId}' thuộc tài khoản hiện tại."
            );
        }

        return NoContent();
    }

    private Guid RequireUserId()
    {
        string? raw =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(raw, out Guid userId))
        {
            throw new ApiException(
                StatusCodes.Status401Unauthorized,
                ErrorCodes.AuthUnauthenticated,
                "Unauthenticated",
                "Token không hợp lệ hoặc không chứa thông tin người dùng."
            );
        }

        return userId;
    }
}
