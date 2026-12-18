using SkiaSharp;
using TagsCloudVisualization.Render.Interfaces;

namespace TagsCloudVisualization.Render;

public class SavePngFormat : IImageFormat
{
    public string Name => "png";
    public string Extension => ".png";

    public void Save(SKBitmap bitmap, Stream stream)
    {
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, quality: 100);
        data.SaveTo(stream);
    }
}