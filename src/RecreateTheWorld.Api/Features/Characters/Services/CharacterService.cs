using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Features.Characters.DTOs;
using RecreateTheWorld.Api.Features.Characters.Repositories;

namespace RecreateTheWorld.Api.Features.Characters.Services;

public sealed class CharacterService : ICharacterService
{
    private readonly ICharacterRepository _repository;

    public CharacterService(ICharacterRepository repository)
    {
        _repository = repository;
    }

    public async Task<CharacterListResponse> GetAllAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken
    )
    {
        int total = await _repository.CountAsync(
            cancellationToken
        );

        List<Character> characters = await _repository.GetAllAsync(
            page,
            pageSize,
            cancellationToken
        );

        return new CharacterListResponse
        {
            Items = characters.Select(MapToCharacterSummary).ToList(),
            Page = page,
            PageSize = pageSize,
            Total = total,
        };
    }

    private static CharacterSummaryResponse MapToCharacterSummary(
        Character character
    ) =>
        new()
        {
            Id = character.Id,
            Name = character.Name,
            ClassName = character.ClassName,
            Description = character.Description,
            Hp = character.Hp,
            Mana = character.Mana,
            Attack = character.Attack,
            AttackSpeed = character.AttackSpeed,
            Defense = character.Defense,
            Speed = character.Speed,
            CriticalRate = character.CriticalRate,
            CriticalDamage = character.CriticalDamage,
            ManaGen = character.ManaGen,
        };
}
