namespace RecreateTheWorld.Api.Features.Characters.DTOs;

public sealed record CharacterListResponse
{
    public IReadOnlyList<CharacterSummaryResponse> Items { get; init; }
        = Array.Empty<CharacterSummaryResponse>();

    public int Page { get; init; }

    public int PageSize { get; init; }

    public int Total { get; init; }
}
