using SixLabors.ImageSharp;
namespace WordCloudGenerator.Rendering
{
    public interface IImageEncoder
    {
        void Save(Image image, string path);
    }
}