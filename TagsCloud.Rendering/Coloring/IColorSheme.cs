using SixLabors.ImageSharp;

namespace TagsCloud.Rendering.Coloring;

public interface IColorSheme
{
    Color GetColor(Tag tag, int index);
}