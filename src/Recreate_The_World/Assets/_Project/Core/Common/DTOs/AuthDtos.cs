using System;

namespace Game.Core.Common.DTOs
{
    [Serializable]
    public sealed class RegisterRequestDto
    {
        public string username;
        public string email;
        public string password;
        public string confirmPassword;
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
}
