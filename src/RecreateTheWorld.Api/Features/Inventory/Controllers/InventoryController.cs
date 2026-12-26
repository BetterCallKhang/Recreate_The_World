using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecreateTheWorld.Api.Core.Common.Constants;
using RecreateTheWorld.Api.Core.Common.Exceptions;
using RecreateTheWorld.Api.Core.Common.Responses;
using RecreateTheWorld.Api.Features.Inventory.DTOs;
using RecreateTheWorld.Api.Features.Inventory.Services;
using Swashbuckle.AspNetCore.Annotations;

namespace RecreateTheWorld.Api.Features.Inventory.Controllers;

[ApiController]
[Authorize]
[Route("api/player-saves/{playerSaveId:guid}/inventory")]
public sealed class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet]
    [SwaggerOperation(
        OperationId = "getPlayerInventory",
        Tags = new[] { "Inventory" },
        Summary = "Lấy danh sách vật phẩm và trạng thái trang bị vũ khí/giáp của player save."
    )]
    [ProducesResponseType(typeof(PlayerInventoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PlayerInventoryResponse>> GetInventory(
        [FromRoute] Guid playerSaveId,
        CancellationToken cancellationToken
    )
    {
        Guid userId = RequireUserId();
        PlayerInventoryResponse? inventory = await _inventoryService.GetInventoryAsync(
            userId,
            playerSaveId,
            cancellationToken
        );

        if (inventory is null)
        {
            throw new ApiException(
                StatusCodes.Status404NotFound,
                ErrorCodes.ResourceNotFound,
                "Player save not found",
                $"Không tìm thấy bản lưu '{playerSaveId}' thuộc tài khoản hiện tại."
            );
        }

        return Ok(inventory);
    }

    [HttpPut]
    [SwaggerOperation(
        OperationId = "syncPlayerInventory",
        Tags = new[] { "Inventory" },
        Summary = "Đồng bộ túi đồ và trạng thái trang bị vũ khí/giáp cho player save."
    )]
    [ProducesResponseType(typeof(PlayerInventoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PlayerInventoryResponse>> SyncInventory(
        [FromRoute] Guid playerSaveId,
        [FromBody] SyncInventoryRequest request,
        CancellationToken cancellationToken
    )
    {
        Guid userId = RequireUserId();
        PlayerInventoryResponse? inventory = await _inventoryService.SyncInventoryAsync(
            userId,
            playerSaveId,
            request,
            cancellationToken
        );

        if (inventory is null)
        {
            throw new ApiException(
                StatusCodes.Status404NotFound,
                ErrorCodes.ResourceNotFound,
                "Player save not found",
                $"Không tìm thấy bản lưu '{playerSaveId}' thuộc tài khoản hiện tại."
            );
        }

        return Ok(inventory);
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
