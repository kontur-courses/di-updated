using System.Drawing;

namespace TagsCloudVisualization.Visualisation.Abstraction;

    public interface IImageSaver
{
    void Save(Image image, string filePath);
}
