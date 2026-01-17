using System.Drawing;

namespace TagCloudContainer;

public class CircularCloudLayouterAdapter : ICloudLayouter
{
    private readonly CircularCloudLayouter _layouter =
        new CircularCloudLayouter(Point.Empty);

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        return _layouter.PutNextRectangle(rectangleSize);
    }
}