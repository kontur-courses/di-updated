using System.Drawing.Imaging;
using TagsCloud.Core.Rendering;

namespace TagsCloud.Core.Rendering.Exporters;

public class PngCloudExporter(IBitmapCloudRenderer renderer)
    : BitmapCloudExporter(renderer, ImageFormat.Png, ".png");
