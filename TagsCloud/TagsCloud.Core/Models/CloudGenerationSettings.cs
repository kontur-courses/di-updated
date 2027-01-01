using System.Drawing;
using TagsCloud.Core.Rendering.Colorers;

namespace TagsCloud.Core.Models;

public sealed record CloudGenerationSettings
{
    public string Algorithm { get; init; } = "circular";
    public IReadOnlyDictionary<string, string> AlgorithmParameters { get; init; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    public string FontFamily { get; init; } = "Arial";
    public float MinFontSize { get; init; } = 14f;
    public float MaxFontSize { get; init; } = 64f;
    public Size ImageSize { get; init; } = new(800, 600);
    public Color BackgroundColor { get; init; } = Color.White;
    public Color ForegroundColor { get; init; } = Color.Black;
    public string ColoringStrategy { get; init; } = SingleColorWordColorer.StrategyName;
    public IReadOnlyDictionary<string, string> ColoringParameters { get; init; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    public string OutputFormat { get; init; } = ".png";
    public int WordPadding { get; init; } = 4;
}
