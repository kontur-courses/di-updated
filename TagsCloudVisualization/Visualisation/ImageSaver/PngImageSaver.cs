using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudVisualization.Infrastructure.Rendering
{
    public class PngImageSaver : IImageSaver
    {

        public void Save(Image image, string filePath)
        {
            ArgumentNullException.ThrowIfNull(image);
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            image.Save(filePath, ImageFormat.Png);
        }
    }
}