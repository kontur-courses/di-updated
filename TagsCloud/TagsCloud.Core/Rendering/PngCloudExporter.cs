using System.Drawing.Imaging;

namespace TagsCloud.Core.Rendering;

public class PngCloudExporter(IBitmapCloudRenderer renderer)
    : BitmapCloudExporter(renderer, ImageFormat.Png, ".png");
