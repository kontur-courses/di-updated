using System.Drawing;
using System.Drawing.Imaging;
using TagCloud.Abstractions;

namespace TagCloud.Implementations;

public class PngSaver : IImageSaver
{
    public void Save(Bitmap image, string path) => image.Save(path, ImageFormat.Png);
}
