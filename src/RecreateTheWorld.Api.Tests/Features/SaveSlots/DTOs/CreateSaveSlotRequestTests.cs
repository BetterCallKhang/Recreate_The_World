using System.ComponentModel.DataAnnotations;
using RecreateTheWorld.Api.Features.SaveSlots.DTOs;

namespace RecreateTheWorld.Api.Tests.Features.SaveSlots.DTOs;

[Trait("Level", "Unit")]
[Trait("Type", "Functional")]
public sealed class CreateSaveSlotRequestTests
{
    [Theory]
    [InlineData("Warrior", (short)1, "Raito")]
    [InlineData("Archer", (short)3, null)]
    [InlineData("Mage", (short)5, "")]
    public void Validate_ValidRequest_ReturnsNoErrors(
        string className,
        short slotIndex,
        string? saveName
    )
    {
        var request = new CreateSaveSlotRequest
        {
            ClassName = className,
            SlotIndex = slotIndex,
            SaveName = saveName,
        };

        var results = Validate(request);

        Assert.Empty(results);
    }

    [Fact]
    public void Validate_EmptyClassName_ReturnsError()
    {
        var request = new CreateSaveSlotRequest { ClassName = string.Empty, SlotIndex = 1 };

        var results = Validate(request);

        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(CreateSaveSlotRequest.ClassName))
        );
    }

    [Fact]
    public void Validate_ClassNameTooLong_ReturnsError()
    {
        var request = new CreateSaveSlotRequest
        {
            ClassName = new string('W', 31),
            SlotIndex = 1,
        };

        var results = Validate(request);

        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(CreateSaveSlotRequest.ClassName))
        );
    }

    [Theory]
    [InlineData((short)0)]
    [InlineData((short)-1)]
    [InlineData((short)6)]
    public void Validate_SlotIndexOutOfRange_ReturnsError(short slotIndex)
    {
        var request = new CreateSaveSlotRequest { ClassName = "Warrior", SlotIndex = slotIndex };

        var results = Validate(request);

        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(CreateSaveSlotRequest.SlotIndex))
        );
    }

    [Fact]
    public void Validate_SaveNameTooLong_ReturnsError()
    {
        var request = new CreateSaveSlotRequest
        {
            ClassName = "Warrior",
            SlotIndex = 1,
            SaveName = new string('s', 101),
        };

        var results = Validate(request);

        Assert.Contains(
            results,
            result => result.MemberNames.Contains(nameof(CreateSaveSlotRequest.SaveName))
        );
    }

    private static List<ValidationResult> Validate(CreateSaveSlotRequest request)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(request);
        Validator.TryValidateObject(request, context, results, validateAllProperties: true);
        return results;
    }
}
