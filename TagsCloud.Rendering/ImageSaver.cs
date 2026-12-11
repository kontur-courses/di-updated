using SixLabors.ImageSharp;

namespace TagsCloud.Rendering;

public class ImageSaver
{
    public void Save(Image image, string filePath)
        => image.Save(filePath);
}