using System.ComponentModel.DataAnnotations;

namespace RecreateTheWorld.Api.Features.SaveSlots.DTOs;

public sealed record CreateSaveSlotRequest
{
    [Required]
    [MaxLength(30)]
    public string ClassName { get; init; } = string.Empty;

    [Range(1, 5)]
    public short SlotIndex { get; init; } = 1;

    [MaxLength(100)]
    public string? SaveName { get; init; }
}
