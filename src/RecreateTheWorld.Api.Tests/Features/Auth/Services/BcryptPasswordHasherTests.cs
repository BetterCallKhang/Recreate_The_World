using RecreateTheWorld.Api.Features.Auth.Services;

namespace RecreateTheWorld.Api.Tests.Features.Auth.Services;

[Trait("Level", "Unit")]
[Trait("Type", "Security")]
public sealed class BcryptPasswordHasherTests
{
    private readonly BcryptPasswordHasher _hasher = new();

    [Fact]
    public void HashAndVerify_MatchingPassword_ReturnsTrue()
    {
        var hash = _hasher.Hash("Str0ng!Passw0rd");

        Assert.NotEqual("Str0ng!Passw0rd", hash);
        Assert.True(_hasher.Verify("Str0ng!Passw0rd", hash));
    }

    [Fact]
    public void HashAndVerify_WrongPassword_ReturnsFalse()
    {
        var hash = _hasher.Hash("Str0ng!Passw0rd");

        Assert.False(_hasher.Verify("Wrong!Passw0rd", hash));
    }

    [Fact]
    public void Verify_EmptyPasswordHash_ReturnsFalseWithoutThrowing()
    {
        var verified = _hasher.Verify("Str0ng!Passw0rd", string.Empty);

        Assert.False(verified);
    }

    [Fact]
    public void Verify_CorruptedPasswordHash_ReturnsFalseWithoutThrowing()
    {
        var verified = _hasher.Verify("Str0ng!Passw0rd", "not-a-valid-bcrypt-hash");

        Assert.False(verified);
    }
}
