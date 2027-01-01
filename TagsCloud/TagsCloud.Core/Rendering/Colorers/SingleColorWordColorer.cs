using System.Drawing;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering.Colorers;

public class SingleColorWordColorer : IWordColorer
{
    public const string StrategyName = "single";

    public string Name => StrategyName;

    public IReadOnlyList<Color> GetColors(CloudLayout layout, CloudGenerationSettings settings)
    {
        var colors = new Color[layout.Words.Count];
        Array.Fill(colors, settings.ForegroundColor);
        return colors;
    }
}
