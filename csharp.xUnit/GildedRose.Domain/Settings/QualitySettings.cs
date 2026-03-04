using System.ComponentModel.DataAnnotations;

namespace GildedRose.Domain.Settings;

public class QualitySettings
{
    public const string SectionName = "Quality";

    [Range(0, int.MaxValue, ErrorMessage = "MinQuality must be 0 or greater.")]
    public int MinQuality { get; init; } = 0;

    [Range(0, 40, ErrorMessage = "MaxQuality must be between 0 and 40.")]
    public int MaxQuality { get; init; } = 40;
}