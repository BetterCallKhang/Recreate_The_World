using System.Threading.Tasks;
using Game.Core.Common.DTOs;
using Game.Core.Common.Responses;
using Game.Core.Interfaces;

namespace Game.UI.Network
{
    public sealed class CharacterApiClient : ICharacterApiClient
    {
        private readonly HttpApiClient _httpClient;

        public CharacterApiClient(string baseUrl)
        {
            _httpClient = new HttpApiClient(baseUrl);
        }

        public Task<ApiResult<CharacterListResponseDto>> GetCharactersAsync()
        {
            return _httpClient.GetJsonAsync<CharacterListResponseDto>("/api/characters");
        }
    }
}
