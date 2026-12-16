using System.ComponentModel.DataAnnotations;
using RecreateTheWorld.Api.Features.Auth.DTOs;

namespace RecreateTheWorld.Api.Tests.Features.Auth.DTOs;

[Trait("Level", "Unit")]
[Trait("Type", "Functional")]
public sealed class RefreshTokenRequestTests
{
    [Fact]
    public void Validate_ValidToken_ReturnsNoErrors()
    {
        var request = new RefreshTokenRequest { RefreshToken = "valid-refresh-token" };

        var results = Validate(request);

        Assert.Empty(results);
    }

    [Fact]
    public void Validate_EmptyToken_ReturnsError()
    {
        var request = new RefreshTokenRequest { RefreshToken = string.Empty };

        var results = Validate(request);

        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(RefreshTokenRequest.RefreshToken))
        );
    }

    [Fact]
    public void Validate_TokenTooLong_ReturnsError()
    {
        var request = new RefreshTokenRequest { RefreshToken = new string('t', 4097) };

        var results = Validate(request);

        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(RefreshTokenRequest.RefreshToken))
        );
    }

    private static List<ValidationResult> Validate(RefreshTokenRequest request)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(request);
        Validator.TryValidateObject(request, context, results, validateAllProperties: true);
        return results;
    }
}
