using System.Drawing;

namespace TagsCloudVisualization.Visualisation.Abstraction;

    public interface IImageSaver
{
    IReadOnlyCollection<string> SupportedExtensions { get; }
    void Save(Image image, string filePath);
}
