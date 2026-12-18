using SixLabors.ImageSharp;

namespace TagsCloud.Rendering.Coloring;

public interface IColorScheme
{
    Color GetColor(Tag tag, int index);
}