namespace TagsCloud.Rendering.ImageSaving;
using SixLabors.ImageSharp;

public class PngImageSaver : IImageSaver
{
    public void SaveImage(Image image, string filePath)
    {
        image.SaveAsPng(filePath);
    }
}