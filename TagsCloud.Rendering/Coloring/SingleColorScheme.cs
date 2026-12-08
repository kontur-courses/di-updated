using SixLabors.ImageSharp;

namespace TagsCloud.Rendering.Coloring;

public class SingleColorScheme(Color color) : IColorSheme
{
    public Color GetColor(Tag tag, int index) => color;
}