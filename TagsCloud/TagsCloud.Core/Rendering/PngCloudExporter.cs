using System.Drawing.Imaging;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering;

public class PngCloudExporter(IBitmapCloudRenderer renderer) : ICloudExporter
{
    private static readonly string[] Extensions = [".png"];
    private readonly IBitmapCloudRenderer renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));

    public IReadOnlyCollection<string> SupportedExtensions => Extensions;

    public byte[] Export(CloudLayout layout, CloudGenerationSettings settings)
    {
        using var bitmap = renderer.Render(layout, settings);
        using var stream = new MemoryStream();
        bitmap.Save(stream, ImageFormat.Png);
        return stream.ToArray();
    }
}
