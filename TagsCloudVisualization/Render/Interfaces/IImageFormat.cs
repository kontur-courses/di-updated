using SkiaSharp;

namespace TagsCloudVisualization.Render.Interfaces;

public interface IImageFormat
{
    string Name { get; }
    string Extension { get; }
    void Save(SKBitmap bitmap, Stream stream);
}