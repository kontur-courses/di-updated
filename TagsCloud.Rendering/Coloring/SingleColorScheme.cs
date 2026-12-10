using SixLabors.ImageSharp;

namespace TagsCloud.Rendering.Coloring;

public class SingleColorScheme(Color color) : IColorScheme
{
    public Color GetColor(Tag tag, int index) => color;
}