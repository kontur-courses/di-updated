using System.Drawing;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering.Colorers;

public abstract class GradientWordColorer : IWordColorer
{
    public const string SecondaryColorParameter = "secondary-color";

    public abstract string Name { get; }

    public IReadOnlyList<Color> GetColors(CloudLayout layout, CloudGenerationSettings settings)
    {
        var secondaryColor = ColoringHelpers.GetSecondaryColor(settings, SecondaryColorParameter);

        if (layout.Words.Count == 0)
            return [];

        return GetColors(layout, settings, secondaryColor);
    }

    protected abstract IReadOnlyList<Color> GetColors(
        CloudLayout layout,
        CloudGenerationSettings settings,
        Color secondaryColor);
}
