using Game.Core.Services;
using NUnit.Framework;

namespace Game.Tests.Core
{
    public sealed class AuthSessionTests
    {
        [TearDown]
        public void TearDown()
        {
            AuthSession.Instance.Clear();
        }

        [Test]
        public void ValidateLoginInput_RejectsInvalidInputs()
        {
            Assert.IsFalse(AuthSession.ValidateLoginInput("", "123456", out _));
            Assert.IsFalse(AuthSession.ValidateLoginInput("invalid-email", "123456", out _));
            Assert.IsFalse(AuthSession.ValidateLoginInput("user@example.com", "", out _));
        }

        [Test]
        public void ValidateLoginInput_AcceptsValidEmailAndPassword()
        {
            Assert.IsTrue(
                AuthSession.ValidateLoginInput("player@example.com", "Secret123!", out string err)
            );
            Assert.AreEqual(string.Empty, err);
        }

        [Test]
        public void SetTokens_AndClear_UpdatesAuthenticationState()
        {
            AuthSession.Instance.SetTokens("access-abc", "refresh-xyz", "Bearer");
            Assert.IsTrue(AuthSession.Instance.IsAuthenticated);
            Assert.AreEqual("access-abc", AuthSession.Instance.AccessToken);
            Assert.AreEqual("refresh-xyz", AuthSession.Instance.RefreshToken);

            AuthSession.Instance.Clear();
            Assert.IsFalse(AuthSession.Instance.IsAuthenticated);
            Assert.IsNull(AuthSession.Instance.AccessToken);
        }
    }
}
