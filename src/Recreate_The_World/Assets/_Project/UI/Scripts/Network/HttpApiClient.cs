using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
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
                ? "http://localhost:5000"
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

                string errorMessage = ExtractErrorMessage(
                    statusCode,
                    responseText,
                    webRequest.error
                );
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

                string errorMessage = ExtractErrorMessage(
                    statusCode,
                    responseText,
                    webRequest.error
                );
                return ApiResult<TResponse>.Failure(statusCode, errorMessage);
            }
        }

        private static string ExtractErrorMessage(
            long statusCode,
            string responseText,
            string fallbackError
        )
        {
            if (statusCode == 0)
            {
                return "Unable to connect to the server. Please check your connection and try again.";
            }

            if (!string.IsNullOrWhiteSpace(responseText))
            {
                try
                {
                    string validationDetails = TryExtractValidationErrors(responseText);
                    if (!string.IsNullOrWhiteSpace(validationDetails))
                    {
                        return validationDetails;
                    }

                    ApiProblemDetailsDto problem = JsonUtility.FromJson<ApiProblemDetailsDto>(
                        responseText
                    );
                    if (problem != null && !string.IsNullOrWhiteSpace(problem.detail))
                    {
                        return TranslateKnownError(problem.detail, statusCode);
                    }

                    if (problem != null && !string.IsNullOrWhiteSpace(problem.title))
                    {
                        return TranslateKnownError(problem.title, statusCode);
                    }
                }
                catch (Exception)
                {
                    // Ignore malformed error JSON and fall back to UnityWebRequest.error.
                }
            }

            return string.IsNullOrWhiteSpace(fallbackError)
                ? "Request failed. Please try again."
                : fallbackError;
        }

        private static string TranslateKnownError(string message, long statusCode)
        {
            string trimmed = message.Trim();
            string lower = trimmed.ToLowerInvariant();

            if (
                statusCode == 409
                || lower.Contains("email đã được")
                || lower.Contains("email đã tồn tại")
                || lower.Contains("already exists")
            )
            {
                return "This email is already registered.";
            }

            if (
                statusCode == 401
                || lower.Contains("email hoặc mật khẩu")
                || lower.Contains("invalid credentials")
            )
            {
                return "Invalid email or password.";
            }

            if (
                statusCode == 403
                || lower.Contains("bị khóa")
                || lower.Contains("vô hiệu")
                || lower.Contains("disabled")
            )
            {
                return "This account has been disabled.";
            }

            if (lower.Contains("dữ liệu gửi lên không hợp lệ"))
            {
                return "Invalid input data. Please check your entries and try again.";
            }

            return trimmed;
        }

        private static string TryExtractValidationErrors(string responseText)
        {
            int errorsIndex = responseText.IndexOf(
                "\"errors\"",
                StringComparison.OrdinalIgnoreCase
            );
            if (errorsIndex < 0)
            {
                return string.Empty;
            }

            int braceStart = responseText.IndexOf('{', errorsIndex);
            if (braceStart < 0)
            {
                return string.Empty;
            }

            int depth = 0;
            int braceEnd = -1;
            for (int i = braceStart; i < responseText.Length; i++)
            {
                if (responseText[i] == '{')
                {
                    depth++;
                }
                else if (responseText[i] == '}')
                {
                    depth--;
                    if (depth == 0)
                    {
                        braceEnd = i;
                        break;
                    }
                }
            }

            if (braceEnd <= braceStart)
            {
                return string.Empty;
            }

            string errorsBlock = responseText.Substring(braceStart, braceEnd - braceStart + 1);
            MatchCollection fieldMatches = Regex.Matches(
                errorsBlock,
                "\"(?<field>[^\"]+)\"\\s*:\\s*\\[(?<items>[^\\]]*)\\]"
            );

            var messages = new List<string>();
            foreach (Match fieldMatch in fieldMatches)
            {
                string field = fieldMatch.Groups["field"].Value;
                string itemsRaw = fieldMatch.Groups["items"].Value;
                MatchCollection itemMatches = Regex.Matches(
                    itemsRaw,
                    "\"(?<msg>(?:\\\\.|[^\"\\\\])*)\""
                );
                foreach (Match itemMatch in itemMatches)
                {
                    string rawMsg = itemMatch.Groups["msg"].Value;
                    string unescaped = Regex.Unescape(rawMsg).Trim();
                    if (!string.IsNullOrWhiteSpace(unescaped))
                    {
                        messages.Add("- " + FormatFieldValidationMessage(field, unescaped));
                    }
                }
            }

            return messages.Count > 0 ? string.Join("\n", messages) : string.Empty;
        }

        private static string FormatFieldValidationMessage(string field, string rawMessage)
        {
            string lowerField = (field ?? string.Empty).Trim().ToLowerInvariant();
            string lowerMsg = (rawMessage ?? string.Empty).ToLowerInvariant();

            if (lowerField == "username")
            {
                if (lowerMsg.Contains("regular expression"))
                {
                    return "Username must contain only letters (A-Z), 3 to 32 characters.";
                }

                if (lowerMsg.Contains("required"))
                {
                    return "Username is required.";
                }

                return "Username: " + rawMessage;
            }

            if (lowerField == "email")
            {
                if (lowerMsg.Contains("valid e-mail") || lowerMsg.Contains("email"))
                {
                    return "Please enter a valid email address (e.g. name@example.com).";
                }

                if (lowerMsg.Contains("required"))
                {
                    return "Email is required.";
                }

                return "Email: " + rawMessage;
            }

            if (lowerField == "password")
            {
                if (lowerMsg.Contains("regular expression"))
                {
                    return "Password must be 8-128 characters with uppercase, lowercase, a number, and a special character.";
                }

                if (lowerMsg.Contains("required"))
                {
                    return "Password is required.";
                }

                return "Password: " + rawMessage;
            }

            if (lowerField == "confirmpassword")
            {
                if (lowerMsg.Contains("do not match") || lowerMsg.Contains("compare"))
                {
                    return "Confirm password does not match.";
                }

                return "Confirm Password: " + rawMessage;
            }

            return string.IsNullOrWhiteSpace(field) ? rawMessage : field + ": " + rawMessage;
        }
    }
}
