using System.Drawing.Imaging;
using TagsCloud.Core.Rendering;

namespace TagsCloud.Core.Rendering.Exporters;

public class JpegCloudExporter(IBitmapCloudRenderer renderer)
    : BitmapCloudExporter(renderer, ImageFormat.Jpeg, ".jpg", ".jpeg");
