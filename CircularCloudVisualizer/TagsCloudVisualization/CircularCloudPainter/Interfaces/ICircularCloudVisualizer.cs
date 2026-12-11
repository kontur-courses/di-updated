using System.Drawing;

namespace FractalPainting.Homework.TagsCloudVisualization.CircularCloudVisualizer.Interfaces;

public interface ICircularCloudVisualizer
{
    Bitmap Visualize(IReadOnlyCollection<Rectangle> rectangles, Size imageSizeInPixels);
}