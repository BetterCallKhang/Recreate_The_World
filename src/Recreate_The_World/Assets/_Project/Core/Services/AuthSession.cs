using System;

namespace Game.Core.Services
{
    // Lưu phiên đăng nhập (JWT access/refresh token) và kiểm tra dữ liệu đầu vào thuần C#.
    public sealed class AuthSession
    {
        public static AuthSession Instance { get; } = new AuthSession();

        public string AccessToken { get; private set; }
        public string RefreshToken { get; private set; }
        public string TokenType { get; private set; }
        public bool IsAuthenticated => !string.IsNullOrWhiteSpace(AccessToken);

        // Lưu cặp token sau khi đăng nhập thành công.
        public void SetTokens(string accessToken, string refreshToken, string tokenType = "Bearer")
        {
            AccessToken = accessToken;
            RefreshToken = refreshToken;
            TokenType = string.IsNullOrWhiteSpace(tokenType) ? "Bearer" : tokenType;
        }

        // Xóa phiên đăng nhập (đăng xuất).
        public void Clear()
        {
            AccessToken = null;
            RefreshToken = null;
            TokenType = null;
        }

        // Kiểm tra nhanh email và mật khẩu trước khi gửi lên Backend API.
        public static bool ValidateLoginInput(
            string email,
            string password,
            out string errorMessage
        )
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Please enter your email.";
                return false;
            }

            string trimmedEmail = email.Trim();
            if (
                trimmedEmail.Length > 255
                || !trimmedEmail.Contains("@")
                || trimmedEmail.StartsWith("@")
                || trimmedEmail.EndsWith("@")
            )
            {
                errorMessage = "Please enter a valid email address.";
                return false;
            }

            if (string.IsNullOrEmpty(password))
            {
                errorMessage = "Please enter your password.";
                return false;
            }

            if (password.Length > 128)
            {
                errorMessage = "Password cannot exceed 128 characters.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }
    }
}
