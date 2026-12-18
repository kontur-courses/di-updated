using System.Drawing;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering;

public abstract class GradientWordColorer : IWordColorer
{
    public const string SecondaryColorParameter = "secondary-color";

    public abstract string Name { get; }

    public Color GetColor(PlacedWord word, CloudLayout layout, CloudGenerationSettings settings)
    {
        var secondaryColor = ColoringHelpers.GetSecondaryColor(settings, SecondaryColorParameter);

        if (layout.Words.Count == 0)
            return settings.ForegroundColor;

        var ratio = CalculateRatio(word, layout);
        return ratio.HasValue
            ? ColoringHelpers.Interpolate(secondaryColor, settings.ForegroundColor, ratio.Value)
            : settings.ForegroundColor;
    }

    protected abstract double? CalculateRatio(PlacedWord word, CloudLayout layout);
}
