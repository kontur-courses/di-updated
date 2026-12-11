using System.Drawing;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Core.Rendering;

public sealed class CyclicColorScheme : IColorScheme
{
    public const string SchemeName = "cyclic";

    public string Name => SchemeName;

    public IReadOnlyList<Color> PickColors(IReadOnlyList<Tag> tags, IReadOnlyList<Color> palette)
    {
        ArgumentNullException.ThrowIfNull(tags);
        ArgumentNullException.ThrowIfNull(palette);
        if (palette.Count == 0)
            throw new ArgumentException("Palette should contain at least one color", nameof(palette));

        return tags
            .Select((_, index) => palette[index % palette.Count])
            .ToList();
    }
}
