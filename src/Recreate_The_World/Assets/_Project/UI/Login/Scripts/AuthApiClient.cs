using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace Game.UI.Login
{
    [Serializable]
    public sealed class LoginRequestDto
    {
        public string email;
        public string password;
    }

    [Serializable]
    public sealed class AuthTokenResponseDto
    {
        public string accessToken;
        public string refreshToken;
        public string tokenType;
        public int expiresIn;
        public int refreshExpiresIn;
    }

    // Gọi API đăng nhập POST /api/auth/login tới Backend .NET 8 bằng UnityWebRequest.
    public static class AuthApiClient
    {
        public static IEnumerator LoginCoroutine(
            string baseUrl,
            string email,
            string password,
            Action<AuthTokenResponseDto> onSuccess,
            Action<string> onError
        )
        {
            string url = $"{baseUrl.TrimEnd('/')}/api/auth/login";
            var payload = new LoginRequestDto { email = email.Trim(), password = password };
            string json = JsonUtility.ToJson(payload);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

            using (var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                request.timeout = 15;

                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    AuthTokenResponseDto response = JsonUtility.FromJson<AuthTokenResponseDto>(
                        request.downloadHandler.text
                    );

                    if (response == null || string.IsNullOrWhiteSpace(response.accessToken))
                    {
                        onError?.Invoke("Phản hồi đăng nhập không hợp lệ từ server.");
                        yield break;
                    }

                    onSuccess?.Invoke(response);
                    yield break;
                }

                string errorMessage = request.responseCode switch
                {
                    400 => "Dữ liệu đăng nhập không hợp lệ.",
                    401 => "Sai email hoặc mật khẩu.",
                    403 => "Tài khoản đã bị vô hiệu hóa.",
                    >= 500 => "Lỗi hệ thống từ server. Vui lòng thử lại sau.",
                    _ => "Không thể kết nối tới server. Kiểm tra Backend API đang chạy.",
                };

                onError?.Invoke(errorMessage);
            }
        }
    }
}
