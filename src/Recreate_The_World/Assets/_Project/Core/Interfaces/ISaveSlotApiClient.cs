using System.Threading.Tasks;
using Game.Core.Common.DTOs;
using Game.Core.Common.Responses;

namespace Game.Core.Interfaces
{
    public interface ISaveSlotApiClient
    {
        Task<ApiResult<SaveSlotResponseDto>> GetMySaveAsync(string accessToken);

        Task<ApiResult<SaveSlotResponseDto>> CreateMySaveAsync(
            string accessToken,
            CreateSaveSlotRequestDto request
        );
    }
}
