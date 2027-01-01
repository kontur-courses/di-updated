using System.Drawing;
using TagsCloud.Core.Common;
using TagsCloud.Core.Models;
using TagsCloud.Core.Rendering;

namespace TagsCloud.Core.Rendering.Colorers;

public class PaletteWordColorer : IWordColorer
{
    public const string StrategyName = "palette";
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

    public string Name => StrategyName;

    public IReadOnlyList<Color> GetColors(CloudLayout layout, CloudGenerationSettings settings)
    {
        var palette = ParsePalette(settings.ColoringParameters);
        var seed = settings.ColoringParameters.GetParameter(SeedParameter, DefaultSeed);
        var colors = new Color[layout.Words.Count];

        if (palette.Count == 1)
        {
            Array.Fill(colors, palette[0]);
            return colors;
        }

        var random = new Random(seed);
        var previousColorIndex = -1;

        for (var i = 0; i < layout.Words.Count; i++)
        {
            var colorIndex = random.Next(palette.Count);
            if (colorIndex == previousColorIndex)
                colorIndex = (colorIndex + 1) % palette.Count;

            previousColorIndex = colorIndex;
            colors[i] = palette[colorIndex];
        }

        return colors;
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
}
