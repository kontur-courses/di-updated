using SkiaSharp;

namespace TagsCloudVisualization.Render.Interfaces;

public interface IColorScheme
{
    SKColor Next(int rank, int total);
}