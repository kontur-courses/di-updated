using System.Drawing;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering;

public class SingleColorWordColorer : IWordColorer
{
    public string Name => "single";

    public Color GetColor(PlacedWord word, CloudLayout layout, CloudGenerationSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return settings.ForegroundColor;
    }
}
