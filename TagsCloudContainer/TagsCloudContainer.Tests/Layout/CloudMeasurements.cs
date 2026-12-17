using System.Drawing;

namespace TagsCloudContainer.Tests.Layout;

public static class CloudMeasurements
{
    public static double GetDensity(this IReadOnlyCollection<Rectangle> rectangles, Point center)
    {
        var rectanglesArea = rectangles.Sum(rectangle => (double)rectangle.Width * rectangle.Height);
        var circleRadius = rectangles
            .SelectMany(GetCorners)
            .Max(corner => corner.GetDistanceTo(center));

        return rectanglesArea / (Math.PI * circleRadius * circleRadius);
    }

    public static double GetDistanceTo(this Point point, Point other)
    {
        var dx = point.X - other.X;
        var dy = point.Y - other.Y;

        return Math.Sqrt(dx * dx + dy * dy);
    }

    private static IEnumerable<Point> GetCorners(Rectangle rectangle)
    {
        return
        [
            new(rectangle.Left, rectangle.Top),
            new(rectangle.Right, rectangle.Top),
            new(rectangle.Left, rectangle.Bottom),
            new(rectangle.Right, rectangle.Bottom)
        ];
    }
}
