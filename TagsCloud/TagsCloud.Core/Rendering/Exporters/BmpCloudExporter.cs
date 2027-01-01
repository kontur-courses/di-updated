using System.Drawing.Imaging;
using TagsCloud.Core.Rendering;

namespace TagsCloud.Core.Rendering.Exporters;

public class BmpCloudExporter(IBitmapCloudRenderer renderer)
    : BitmapCloudExporter(renderer, ImageFormat.Bmp, ".bmp");
