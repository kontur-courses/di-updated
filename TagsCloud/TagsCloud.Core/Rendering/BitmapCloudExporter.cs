using System.Drawing.Imaging;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering;

public abstract class BitmapCloudExporter(
    IBitmapCloudRenderer renderer,
    ImageFormat imageFormat,
    params string[] supportedExtensions) : ICloudExporter
{
    private readonly IReadOnlyCollection<string> extensions = Array.AsReadOnly(supportedExtensions);

    public IReadOnlyCollection<string> SupportedExtensions => extensions;

    public byte[] Export(CloudLayout layout, CloudGenerationSettings settings)
    {
        using var bitmap = renderer.Render(layout, settings);
        using var stream = new MemoryStream();
        bitmap.Save(stream, imageFormat);
        return stream.ToArray();
    }
}
