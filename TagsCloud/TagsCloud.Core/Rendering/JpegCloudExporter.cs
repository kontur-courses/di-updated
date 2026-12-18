using System.Drawing.Imaging;

namespace TagsCloud.Core.Rendering;

public class JpegCloudExporter(IBitmapCloudRenderer renderer)
    : BitmapCloudExporter(renderer, ImageFormat.Jpeg, ".jpg", ".jpeg");
