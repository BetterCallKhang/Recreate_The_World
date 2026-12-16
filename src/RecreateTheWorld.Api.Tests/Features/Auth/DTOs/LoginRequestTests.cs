using System.ComponentModel.DataAnnotations;
using RecreateTheWorld.Api.Features.Auth.DTOs;

namespace RecreateTheWorld.Api.Tests.Features.Auth.DTOs;

[Trait("Level", "Unit")]
[Trait("Type", "Functional")]
public sealed class LoginRequestTests
{
    [Fact]
    public void Validate_ValidRequest_ReturnsNoErrors()
    {
        var request = new LoginRequest
        {
            Email = "player@example.com",
            Password = "Str0ng!Passw0rd",
        };

        var results = Validate(request);

        Assert.Empty(results);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Validate_InvalidEmail_ReturnsError(string email)
    {
        var request = new LoginRequest
        {
            Email = email,
            Password = "Str0ng!Passw0rd",
        };

        var results = Validate(request);

        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(LoginRequest.Email))
        );
    }

    [Fact]
    public void Validate_EmailTooLong_ReturnsError()
    {
        var longEmail = new string('a', 244) + "@example.com";
        var request = new LoginRequest
        {
            Email = longEmail,
            Password = "Str0ng!Passw0rd",
        };

        var results = Validate(request);

        Assert.Equal(256, longEmail.Length);
        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(LoginRequest.Email))
        );
    }

    [Fact]
    public void Validate_EmptyPassword_ReturnsError()
    {
        var request = new LoginRequest
        {
            Email = "player@example.com",
            Password = string.Empty,
        };

        var results = Validate(request);

        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(LoginRequest.Password))
        );
    }

    [Fact]
    public void Validate_PasswordTooLong_ReturnsError()
    {
        var longPassword = new string('a', 129);
        var request = new LoginRequest
        {
            Email = "player@example.com",
            Password = longPassword,
        };

        var results = Validate(request);

        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(LoginRequest.Password))
        );
    }

    private static List<ValidationResult> Validate(LoginRequest request)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(request);
        Validator.TryValidateObject(request, context, results, validateAllProperties: true);
        return results;
    }
}
