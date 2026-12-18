using SkiaSharp;
using TagsCloudVisualization.Render.Interfaces;

namespace TagsCloudVisualization.Render;

public class RandomColorScheme : IColorScheme
{
    private readonly Random random;

    public RandomColorScheme(Random random)
    {
        this.random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public SKColor Next(int rank, int total) => new(
        red: (byte)random.Next(256),
        green: (byte)random.Next(256),
        blue: (byte)random.Next(256),
        alpha: 255);
}