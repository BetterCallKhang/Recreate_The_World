using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecreateTheWorld.Api.Core.Common.Constants;
using RecreateTheWorld.Api.Core.Common.Exceptions;
using RecreateTheWorld.Api.Core.Common.Responses;
using RecreateTheWorld.Api.Features.Items.DTOs;
using RecreateTheWorld.Api.Features.Items.Services;
using Swashbuckle.AspNetCore.Annotations;

namespace RecreateTheWorld.Api.Features.Items.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/items")]
public sealed class ItemsController : ControllerBase
{
    private readonly IItemService _itemService;

    public ItemsController(IItemService itemService)
    {
        _itemService = itemService;
    }

    [HttpGet]
    [SwaggerOperation(
        OperationId = "listItems",
        Tags = new[] { "Items" },
        Summary = "Lấy danh sách item từ database (hỗ trợ lọc theo category và rarity)."
    )]
    [ProducesResponseType(typeof(IReadOnlyList<ItemSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<ItemSummaryResponse>>> GetAll(
        [FromQuery] string? category,
        [FromQuery] string? rarity,
        CancellationToken cancellationToken
    )
    {
        IReadOnlyList<ItemSummaryResponse> items = await _itemService.GetAllAsync(
            category,
            rarity,
            cancellationToken
        );
        return Ok(items);
    }

    [HttpGet("{itemId:guid}/weapon")]
    [SwaggerOperation(
        OperationId = "getItemWeapon",
        Tags = new[] { "Items" },
        Summary = "Lấy chi tiết chỉ số vũ khí theo itemId từ database."
    )]
    [ProducesResponseType(typeof(WeaponDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<WeaponDetailResponse>> GetWeaponDetail(
        [FromRoute] Guid itemId,
        CancellationToken cancellationToken
    )
    {
        WeaponDetailResponse? weapon = await _itemService.GetWeaponByItemIdAsync(
            itemId,
            cancellationToken
        );
        if (weapon is null)
        {
            throw new ApiException(
                StatusCodes.Status404NotFound,
                ErrorCodes.ResourceNotFound,
                "Weapon not found",
                $"Không tìm thấy chi tiết vũ khí cho item '{itemId}'."
            );
        }

        return Ok(weapon);
    }
}
