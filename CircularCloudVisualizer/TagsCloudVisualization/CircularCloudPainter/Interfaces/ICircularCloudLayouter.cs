using System.Drawing;

namespace FractalPainting.Homework.TagsCloudVisualization.CircularCloudVisualizer.Interfaces;

public interface ICircularCloudLayouter
{
    Point Center { get; }
    public Rectangle PutNextRectangle(Size rectangleSize);
}
