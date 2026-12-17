using System.Drawing;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Core.Rendering;

public sealed class FrequencyColorScheme : IColorScheme
{
    public const string SchemeName = "frequency";

    public string Name => SchemeName;

    public IReadOnlyList<Color> PickColors(IReadOnlyList<Tag> tags, IReadOnlyList<Color> palette)
    {
        ArgumentNullException.ThrowIfNull(tags);
        ArgumentNullException.ThrowIfNull(palette);
        if (palette.Count == 0)
            throw new ArgumentException("Palette should contain at least one color", nameof(palette));

        if (tags.Count == 0)
            return [];

        var maxFrequency = tags.Max(tag => tag.Frequency);
        var minFrequency = tags.Min(tag => tag.Frequency);
        return tags
            .Select(tag => palette[GetColorIndex(tag.Frequency, minFrequency, maxFrequency, palette.Count)])
            .ToList();
    }

    private static int GetColorIndex(int frequency, int minFrequency, int maxFrequency, int colorsCount)
    {
        if (minFrequency == maxFrequency)
            return 0;

        var rarity = (double)(maxFrequency - frequency) / (maxFrequency - minFrequency);
        return (int)Math.Round(rarity * (colorsCount - 1));
    }
}
