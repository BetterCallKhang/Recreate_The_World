using System.ComponentModel.DataAnnotations;
using RecreateTheWorld.Api.Features.Auth.DTOs;

namespace RecreateTheWorld.Api.Tests.Features.Auth.DTOs;

[Trait("Level", "Unit")]
[Trait("Type", "Functional")]
public sealed class RegisterRequestTests
{
    [Fact]
    public void Validate_ValidRequest_ReturnsNoErrors()
    {
        var request = CreateValidRequest();

        var results = Validate(request);

        Assert.Empty(results);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
    [InlineData("abc123")]
    [InlineData("abc_def")]
    public void Validate_InvalidUsername_ReturnsError(string username)
    {
        var request = CreateValidRequest() with { Username = username };

        var results = Validate(request);

        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(RegisterRequest.Username))
        );
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Validate_InvalidEmail_ReturnsError(string email)
    {
        var request = CreateValidRequest() with { Email = email };

        var results = Validate(request);

        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(RegisterRequest.Email))
        );
    }

    [Fact]
    public void Validate_EmailTooLong_ReturnsError()
    {
        var longEmail = new string('a', 244) + "@example.com"; // 256 chars
        var request = CreateValidRequest() with { Email = longEmail };

        var results = Validate(request);

        Assert.Equal(256, longEmail.Length);
        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(RegisterRequest.Email))
        );
    }

    [Theory]
    [InlineData("Ab1!efg", "Ab1!efg")]
    [InlineData("abcdefg1!", "abcdefg1!")]
    [InlineData("ABCDEFG1!", "ABCDEFG1!")]
    [InlineData("Abcdefgh!", "Abcdefgh!")]
    [InlineData("Abcdefg12", "Abcdefg12")]
    public void Validate_InvalidPassword_ReturnsError(string password, string confirmPassword)
    {
        var request = CreateValidRequest() with
        {
            Password = password,
            ConfirmPassword = confirmPassword,
        };

        var results = Validate(request);

        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(RegisterRequest.Password))
        );
    }

    [Fact]
    public void Validate_PasswordTooLong_ReturnsError()
    {
        var longPassword = "Aa1!" + new string('b', 125); // 129 chars
        var request = CreateValidRequest() with
        {
            Password = longPassword,
            ConfirmPassword = longPassword,
        };

        var results = Validate(request);

        Assert.Equal(129, longPassword.Length);
        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(RegisterRequest.Password))
        );
    }

    [Fact]
    public void Validate_ConfirmPasswordMismatch_ReturnsError()
    {
        var request = CreateValidRequest() with { ConfirmPassword = "Str0ng!Passw0rd2" };

        var results = Validate(request);

        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(RegisterRequest.ConfirmPassword))
        );
    }

    private static RegisterRequest CreateValidRequest() =>
        new()
        {
            Username = "Player",
            Email = "player@example.com",
            Password = "Str0ng!Passw0rd",
            ConfirmPassword = "Str0ng!Passw0rd",
        };

    private static List<ValidationResult> Validate(RegisterRequest request)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), results, true);
        return results;
    }
}
