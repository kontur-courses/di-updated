using System.Drawing;

namespace TagCloudContainer;

public class CircularCloudLayouterAdapter : ICloudLayouter
{
    private readonly CircularCloudLayouter _layouter;

    public CircularCloudLayouterAdapter(Point center) 
    {
        _layouter = new CircularCloudLayouter(center);
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        return _layouter.PutNextRectangle(rectangleSize);
    }
}