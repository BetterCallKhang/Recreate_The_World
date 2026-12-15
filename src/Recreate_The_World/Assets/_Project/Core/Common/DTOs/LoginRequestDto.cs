using System;

namespace Game.Core.Common.DTOs
{
    [Serializable]
    public sealed class LoginRequestDto
    {
        public string email;
        public string password;
    }
}
