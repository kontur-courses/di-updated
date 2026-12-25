using System.Drawing;
using System.Drawing.Imaging;
using TagsCloudVisualization.Visualisation.Abstraction;


namespace TagsCloudVisualization.Visualisation.ImageSaver
{
    public class PngImageSaver : IImageSaver
    {
        public IReadOnlyCollection<string> SupportedExtensions => [".png"];

        public void Save(Image image, string filePath)
        {
            ArgumentNullException.ThrowIfNull(image);
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            image.Save(filePath, ImageFormat.Png);
        }
    }
}