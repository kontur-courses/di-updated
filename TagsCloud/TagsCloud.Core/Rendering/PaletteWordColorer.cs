using System.Drawing;
using TagsCloud.Core.Common;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering;

public class PaletteWordColorer : IWordColorer
{
    public const string PaletteParameter = "palette";
    public const string SeedParameter = "seed";

    private const int DefaultSeed = 452;

    private static readonly IReadOnlyList<Color> DefaultPalette =
    [
        Color.FromArgb(0xE3, 0xFD, 0xFD),
        Color.FromArgb(0xCB, 0xF1, 0xF5),
        Color.FromArgb(0xA6, 0xE3, 0xE9),
        Color.FromArgb(0x71, 0xC9, 0xCE)
    ];

    public string Name => "palette";

    public Color GetColor(PlacedWord word, CloudLayout layout, CloudGenerationSettings settings)
    {
        var palette = ParsePalette(settings.ColoringParameters);
        var seed = settings.ColoringParameters.GetParameter(SeedParameter, DefaultSeed);
        var wordIndex = FindWordIndex(layout.Words, word);

        if (wordIndex < 0)
        {
            var fallbackIndex = (int)((uint)(StringComparer.Ordinal.GetHashCode(word.Word) ^ seed) % (uint)palette.Count);
            return palette[fallbackIndex];
        }

        return palette[PickColorIndex(wordIndex, palette.Count, seed)];
    }

    private static int PickColorIndex(int wordIndex, int paletteCount, int seed)
    {
        if (paletteCount == 1)
            return 0;

        var random = new Random(seed);
        var colorIndex = 0;
        var previousColorIndex = -1;

        for (var i = 0; i <= wordIndex; i++)
        {
            colorIndex = random.Next(paletteCount);
            if (colorIndex == previousColorIndex)
                colorIndex = (colorIndex + 1) % paletteCount;

            previousColorIndex = colorIndex;
        }

        return colorIndex;
    }

    private static IReadOnlyList<Color> ParsePalette(IReadOnlyDictionary<string, string> parameters)
    {
        var rawPalette = parameters.GetParameter(PaletteParameter);
        if (rawPalette is null)
            return DefaultPalette;

        var entries = rawPalette.Split([',', ';'], StringSplitOptions.TrimEntries);
        if (entries.Length == 0 || entries.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Palette must contain valid non-empty colors.", nameof(parameters));

        return [.. entries.Select(entry => ColorParser.Parse(entry, nameof(parameters)))];
    }

    private static int FindWordIndex(IReadOnlyList<PlacedWord> words, PlacedWord target)
    {
        for (var i = 0; i < words.Count; i++)
        {
            if (ReferenceEquals(words[i], target))
                return i;
        }

        for (var i = 0; i < words.Count; i++)
        {
            if (Equals(words[i], target))
                return i;
        }

        return -1;
    }
}
