using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecreateTheWorld.Api.Core.Common.Responses;
using RecreateTheWorld.Api.Features.Characters.DTOs;
using RecreateTheWorld.Api.Features.Characters.Services;
using Swashbuckle.AspNetCore.Annotations;

namespace RecreateTheWorld.Api.Features.Characters.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/characters")]
public sealed class CharactersController : ControllerBase
{
    private readonly ICharacterService _characterService;

    public CharactersController(ICharacterService characterService)
    {
        _characterService = characterService;
    }

    [HttpGet]
    [SwaggerOperation(
        OperationId = "listCharacters",
        Tags = new[] { "Characters" },
        Summary = "Lấy danh sách nhân vật và chỉ số gốc từ database."
    )]
    [ProducesResponseType(
        typeof(CharacterListResponse),
        StatusCodes.Status200OK
    )]
    [ProducesResponseType(
        typeof(ApiProblemDetails),
        StatusCodes.Status400BadRequest
    )]
    [ProducesResponseType(
        typeof(ApiProblemDetails),
        StatusCodes.Status500InternalServerError
    )]
    public async Task<ActionResult<CharacterListResponse>> GetAll(
        [FromQuery, Range(1, int.MaxValue / 100 + 1)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20,
        CancellationToken cancellationToken = default
    )
    {
        CharacterListResponse characters =
            await _characterService.GetAllAsync(
                page,
                pageSize,
                cancellationToken
            );

        return Ok(characters);
    }
}
