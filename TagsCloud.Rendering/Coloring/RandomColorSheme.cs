using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace TagsCloud.Rendering.Coloring;

public class RandomColorSheme(Random random) : IColorSheme
{
    public Color GetColor(Tag tag, int index)
    {
        var pixel = new Rgb24(
            (byte)random.Next(256),
            (byte)random.Next(256),
            (byte)random.Next(256));

        return Color.FromPixel(pixel);
    }
}
