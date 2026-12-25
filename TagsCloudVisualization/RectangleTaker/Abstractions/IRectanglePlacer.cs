using System.Drawing;

namespace TagsCloudVisualization.RectangleTaker.Abstractions
{
    public interface IRectanglePlacer
    {
        Rectangle PutNextRectangle(Size rectangleSize);
    }
}
