using SixLabors.ImageSharp;

namespace TagsCloud.Rendering.ImageSaving;

public interface IImageSaver
{
    void SaveImage(Image image, string filePath);
}