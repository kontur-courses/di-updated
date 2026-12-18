using System.Drawing;

namespace TagsCloudVisualization.Layout.Interfaces;

public interface IRectanglePositionFinder
{
    Point GetNextRectanglePosition(Size rectangleSize, RectangleGrid grid);
}