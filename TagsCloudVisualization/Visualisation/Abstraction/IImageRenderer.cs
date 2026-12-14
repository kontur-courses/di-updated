using System.Drawing;
using TagsCloudVisualization.WordWorker.Model;

public interface IImageRenderer
{
    Image Render(IReadOnlyList<PlacedWord> words, IColoringStrategy coloring);
}
