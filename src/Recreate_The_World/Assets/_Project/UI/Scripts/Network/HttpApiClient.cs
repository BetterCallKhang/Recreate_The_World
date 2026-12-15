using System;
using System.Text;
using System.Threading.Tasks;
using Game.Core.Common.Responses;
using UnityEngine;
using UnityEngine.Networking;

namespace Game.UI.Network
{
    public sealed class HttpApiClient
    {
        private readonly string _baseUrl;

        public HttpApiClient(string baseUrl)
        {
            _baseUrl = string.IsNullOrWhiteSpace(baseUrl)
                ? "http://localhost:8080"
                : baseUrl.TrimEnd('/');
        }

        public async Task<ApiResult<TResponse>> GetJsonAsync<TResponse>(
            string path,
            string bearerToken = null
        )
        {
            string url = _baseUrl + path;

            using (var webRequest = UnityWebRequest.Get(url))
            {
                webRequest.SetRequestHeader("Accept", "application/json");
                if (!string.IsNullOrWhiteSpace(bearerToken))
                {
                    webRequest.SetRequestHeader("Authorization", "Bearer " + bearerToken);
                }

                UnityWebRequestAsyncOperation operation = webRequest.SendWebRequest();
                var tcs = new TaskCompletionSource<bool>();
                operation.completed += _ => tcs.TrySetResult(true);
                await tcs.Task;

                long statusCode = webRequest.responseCode;
                string responseText =
                    webRequest.downloadHandler != null
                        ? webRequest.downloadHandler.text
                        : string.Empty;

                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    TResponse data = string.IsNullOrWhiteSpace(responseText)
                        ? default(TResponse)
                        : JsonUtility.FromJson<TResponse>(responseText);
                    return ApiResult<TResponse>.Success(statusCode, data);
                }

                string errorMessage = ExtractErrorMessage(responseText, webRequest.error);
                return ApiResult<TResponse>.Failure(statusCode, errorMessage);
            }
        }

        public async Task<ApiResult<TResponse>> PostJsonAsync<TRequest, TResponse>(
            string path,
            TRequest request,
            string bearerToken = null
        )
        {
            if (request == null)
            {
                return ApiResult<TResponse>.Failure(400, "Request payload cannot be null.");
            }

            string url = _baseUrl + path;
            string json = JsonUtility.ToJson(request);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

            using (var webRequest = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
            {
                webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
                webRequest.downloadHandler = new DownloadHandlerBuffer();
                webRequest.SetRequestHeader("Content-Type", "application/json");
                webRequest.SetRequestHeader("Accept", "application/json");
                if (!string.IsNullOrWhiteSpace(bearerToken))
                {
                    webRequest.SetRequestHeader("Authorization", "Bearer " + bearerToken);
                }

                UnityWebRequestAsyncOperation operation = webRequest.SendWebRequest();
                var tcs = new TaskCompletionSource<bool>();
                operation.completed += _ => tcs.TrySetResult(true);
                await tcs.Task;

                long statusCode = webRequest.responseCode;
                string responseText =
                    webRequest.downloadHandler != null
                        ? webRequest.downloadHandler.text
                        : string.Empty;

                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    TResponse data = string.IsNullOrWhiteSpace(responseText)
                        ? default(TResponse)
                        : JsonUtility.FromJson<TResponse>(responseText);
                    return ApiResult<TResponse>.Success(statusCode, data);
                }

                string errorMessage = ExtractErrorMessage(responseText, webRequest.error);
                return ApiResult<TResponse>.Failure(statusCode, errorMessage);
            }
        }

        private static string ExtractErrorMessage(string responseText, string fallbackError)
        {
            if (!string.IsNullOrWhiteSpace(responseText))
            {
                try
                {
                    ApiProblemDetailsDto problem = JsonUtility.FromJson<ApiProblemDetailsDto>(
                        responseText
                    );
                    if (problem != null)
                    {
                        if (!string.IsNullOrWhiteSpace(problem.detail))
                        {
                            return problem.detail;
                        }

                        if (!string.IsNullOrWhiteSpace(problem.title))
                        {
                            return problem.title;
                        }
                    }
                }
                catch (Exception)
                {
                    // Ignore malformed error JSON and fall back to UnityWebRequest.error.
                }
            }

            return string.IsNullOrWhiteSpace(fallbackError) ? "Request failed." : fallbackError;
        }
    }
}
