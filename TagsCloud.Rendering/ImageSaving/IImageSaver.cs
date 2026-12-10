using SixLabors.ImageSharp;

namespace TagsCloud.Rendering.ImageSaving;

public interface IImageSaver
{
    void Save(Image image, string filePath);
}