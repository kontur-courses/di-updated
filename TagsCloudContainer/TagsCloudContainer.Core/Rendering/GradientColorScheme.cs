using System.Drawing;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Core.Rendering;

public sealed class GradientColorScheme : IColorScheme
{
    public const string SchemeName = "gradient";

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
            .Select(tag => Interpolate(palette[0], palette[^1], GetRarity(tag.Frequency, minFrequency, maxFrequency)))
            .ToList();
    }

    private static double GetRarity(int frequency, int minFrequency, int maxFrequency)
    {
        if (minFrequency == maxFrequency)
            return 0;

        return MathF.Round((float)(maxFrequency - frequency) / (maxFrequency - minFrequency), 2);
    }

    private static Color Interpolate(Color from, Color to, double ratio)
    {
        return Color.FromArgb(
            Interpolate(from.A, to.A, ratio),
            Interpolate(from.R, to.R, ratio),
            Interpolate(from.G, to.G, ratio),
            Interpolate(from.B, to.B, ratio));
    }

    private static int Interpolate(int from, int to, double ratio)
    {
        return (int)Math.Round(from + (to - from) * ratio);
    }
}
