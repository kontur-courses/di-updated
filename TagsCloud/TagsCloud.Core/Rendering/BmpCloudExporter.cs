using System.Drawing.Imaging;

namespace TagsCloud.Core.Rendering;

public class BmpCloudExporter(IBitmapCloudRenderer renderer)
    : BitmapCloudExporter(renderer, ImageFormat.Bmp, ".bmp");
