namespace TagsCloud.Rendering.ImageSaving;
using SixLabors.ImageSharp;

public class ImageSaver : IImageSaver
{
    public void Save(Image image, string filePath)
        => image.Save(filePath);
}