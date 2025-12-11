using System.Drawing;

namespace TagCloud;

public class CircularCloudLayouter : ICircularCloudLayouter
{
    private readonly List<Rectangle> rectanglesInLayout;
    private readonly IEnumerator<Point> pointsOnSpiral;
    private readonly ISpiral spiral;

    public Point Center { get; }

    public IEnumerable<Rectangle> Rectangles => rectanglesInLayout;
    
    public CircularCloudLayouter(ISpiral spiral)
    {
        Center = spiral.Center;
        rectanglesInLayout = new();
        this.spiral = spiral;
        pointsOnSpiral = spiral.GetPointsOnSpiral().GetEnumerator();
    }
    
    public CircularCloudLayouter(Point point)
    {
        Center = point;
        rectanglesInLayout = new();
        spiral = new Spiral(point);
        pointsOnSpiral = spiral.GetPointsOnSpiral().GetEnumerator();
    }

    public CircularCloudLayouter() : this(new Spiral())
    {
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        if (rectangleSize.Width <= 0 || rectangleSize.Height <= 0)
            throw new ArgumentException("Rectangle width and height must be positive");
        
        var currentRectangle = CreateNewRectangle(rectangleSize);
        rectanglesInLayout.Add(currentRectangle);
        return currentRectangle;
    }

    private Rectangle CreateNewRectangle(Size rectangleSize)
    {
        Rectangle rectangle;
        do
        {
            pointsOnSpiral.MoveNext();
            var rectangleLocation = GetUpLeftCorner(pointsOnSpiral.Current, rectangleSize);
            rectangle = new Rectangle(rectangleLocation, rectangleSize);
        }
        while (rectanglesInLayout.Any(rect => rect.IntersectsWith(rectangle)));

        return rectangle;
    }

    private Point GetUpLeftCorner(Point rectangleCenter, Size rectangleSize)
    {
        return rectangleCenter - rectangleSize / 2;
    }
}