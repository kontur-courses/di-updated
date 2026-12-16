using System.Drawing;
using TagsCloudVisualization.WordWorker.Model;

namespace TagsCloudVisualization.Visualisation.Abstraction;

public interface IImageRenderer
{
    Image Render(IReadOnlyList<PlacedWord> words, IColoringStrategy coloring);
}
