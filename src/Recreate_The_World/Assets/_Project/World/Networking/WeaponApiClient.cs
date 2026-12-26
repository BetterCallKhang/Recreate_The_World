using System.Threading.Tasks;
using Game.Core.Common.DTOs;
using Game.Core.Common.Entities;
using Game.Core.Common.Responses;
using Game.Core.Interfaces;
using UnityEngine;
using UnityEngine.Networking;

namespace Game.World.Networking
{
    // Client HTTP ở tầng Game.World triển khai IWeaponApiClient cho GET /api/items/{itemId}/weapon.
    public sealed class WeaponApiClient : IWeaponApiClient
    {
        private readonly string _baseUrl;
        private readonly int _timeoutSeconds;

        public WeaponApiClient(string baseUrl, int timeoutSeconds = 5)
        {
            _baseUrl = string.IsNullOrWhiteSpace(baseUrl)
                ? "http://localhost:5000"
                : baseUrl.TrimEnd('/');
            _timeoutSeconds = Mathf.Max(1, timeoutSeconds);
        }

        public async Task<ApiResult<WeaponRecord>> GetWeaponByItemIdAsync(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return ApiResult<WeaponRecord>.Failure(400, "ItemId cannot be empty.");
            }

            string url = $"{_baseUrl}/api/items/{itemId}/weapon";
            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                request.timeout = _timeoutSeconds;
                request.SetRequestHeader("Accept", "application/json");

                UnityWebRequestAsyncOperation operation = request.SendWebRequest();
                var tcs = new TaskCompletionSource<bool>();
                operation.completed += _ => tcs.TrySetResult(true);
                await tcs.Task;

                long statusCode = request.responseCode;
                string responseText =
                    request.downloadHandler != null ? request.downloadHandler.text : string.Empty;

                if (request.result != UnityWebRequest.Result.Success)
                {
                    string error = string.IsNullOrWhiteSpace(request.error)
                        ? "Request failed."
                        : request.error;
                    return ApiResult<WeaponRecord>.Failure(statusCode, error);
                }

                if (string.IsNullOrWhiteSpace(responseText))
                {
                    return ApiResult<WeaponRecord>.Failure(statusCode, "Empty weapon response.");
                }

                WeaponResponseDto dto = JsonUtility.FromJson<WeaponResponseDto>(responseText);
                if (dto == null || string.IsNullOrWhiteSpace(dto.name))
                {
                    return ApiResult<WeaponRecord>.Failure(statusCode, "Invalid weapon payload.");
                }

                return ApiResult<WeaponRecord>.Success(statusCode, dto.ToWeaponRecord());
            }
        }
    }
}
