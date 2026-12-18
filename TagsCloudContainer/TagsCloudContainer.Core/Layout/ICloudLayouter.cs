using System.Drawing;

namespace TagsCloudContainer.Core.Layout;

public interface ICloudLayouter
{
    Point Center { get; }

    IReadOnlyList<Rectangle> Rectangles { get; }

    Rectangle PutNextRectangle(Size rectangleSize);
}
