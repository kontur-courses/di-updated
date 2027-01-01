using System.Drawing.Imaging;
using TagsCloud.Core.Models;
using TagsCloud.Core.Rendering;

namespace TagsCloud.Core.Rendering.Exporters;

public abstract class BitmapCloudExporter(
    IBitmapCloudRenderer renderer,
    ImageFormat imageFormat,
    params string[] supportedExtensions) : ICloudExporter
{
    public IReadOnlyCollection<string> SupportedExtensions { get; } = Array.AsReadOnly(supportedExtensions);

    public byte[] Export(CloudLayout layout, CloudGenerationSettings settings)
    {
        using var bitmap = renderer.Render(layout, settings);
        using var stream = new MemoryStream();
        bitmap.Save(stream, imageFormat);
        return stream.ToArray();
    }
}
