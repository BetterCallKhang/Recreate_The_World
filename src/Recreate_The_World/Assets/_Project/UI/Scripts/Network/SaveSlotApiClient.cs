using System.Threading.Tasks;
using Game.Core.Common.DTOs;
using Game.Core.Common.Responses;
using Game.Core.Interfaces;

namespace Game.UI.Network
{
    public sealed class SaveSlotApiClient : ISaveSlotApiClient
    {
        private readonly HttpApiClient _httpClient;

        public SaveSlotApiClient(string baseUrl)
        {
            _httpClient = new HttpApiClient(baseUrl);
        }

        public Task<ApiResult<SaveSlotResponseDto>> GetMySaveAsync(string accessToken)
        {
            return _httpClient.GetJsonAsync<SaveSlotResponseDto>("/api/save-slots/me", accessToken);
        }

        public Task<ApiResult<SaveSlotResponseDto>> CreateMySaveAsync(
            string accessToken,
            CreateSaveSlotRequestDto request
        )
        {
            return _httpClient.PostJsonAsync<CreateSaveSlotRequestDto, SaveSlotResponseDto>(
                "/api/save-slots/me",
                request,
                accessToken
            );
        }
    }
}
