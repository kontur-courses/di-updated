using System.Drawing;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Core.Rendering;

public interface IColorScheme
{
    string Name { get; }

    IReadOnlyList<Color> PickColors(IReadOnlyList<Tag> tags, IReadOnlyList<Color> palette);
}
