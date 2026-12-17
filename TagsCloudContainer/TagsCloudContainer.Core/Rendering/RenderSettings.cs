using System.Drawing;

namespace TagsCloudContainer.Core.Rendering;

public sealed record RenderSettings
{
    public const string DefaultColorSchemeName = CyclicColorScheme.SchemeName;

    public static RenderSettings Default { get; } = new(
        new Size(DefaultImageWidth, DefaultImageHeight),
        Color.White,
        [Color.SteelBlue, Color.Orange, Color.SeaGreen, Color.IndianRed],
        DefaultColorSchemeName);

    public Size ImageSize { get; }
    public Color BackgroundColor { get; }
    public IReadOnlyList<Color> Palette { get; }
    public string ColorSchemeName { get; }

    private const int DefaultImageWidth = 1600;
    private const int DefaultImageHeight = 1200;

    public RenderSettings(Size imageSize, Color backgroundColor, IReadOnlyList<Color> palette, string colorSchemeName)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(imageSize.Width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(imageSize.Height);
        ArgumentNullException.ThrowIfNull(palette);
        if (palette.Count == 0)
            throw new ArgumentException("Palette should contain at least one color", nameof(palette));
        ArgumentException.ThrowIfNullOrWhiteSpace(colorSchemeName);

        ImageSize = imageSize;
        BackgroundColor = backgroundColor;
        Palette = palette;
        ColorSchemeName = colorSchemeName;
    }
}
