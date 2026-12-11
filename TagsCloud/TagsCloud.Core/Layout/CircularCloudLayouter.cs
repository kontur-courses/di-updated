using System.Drawing;

namespace TagsCloud.Core.Layout;

public class CircularCloudLayouter(Point center, float radiusStep = 0.5f, double angleStep = 0.05) : ICloudLayouter
{
    private readonly float radiusStep = ValidatePositive(radiusStep, nameof(radiusStep));
    private readonly double angleStep = ValidatePositive(angleStep, nameof(angleStep));
    private readonly List<Rectangle> placedRectangles = [];

    public Point Center { get; } = center;
    public IReadOnlyList<Rectangle> PlacedRectangles => placedRectangles;

    public CircularCloudLayouter() : this(Point.Empty)
    {
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rectangleSize.Width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rectangleSize.Height);

        var rectangle = FindPositionFor(rectangleSize);
        rectangle = CompactRectangle(rectangle);

        placedRectangles.Add(rectangle);
        return rectangle;
    }

    private Rectangle FindPositionFor(Size rectangleSize)
    {
        return GetRectanglePositions()
            .Select(point => CreateRectangleCenteredAt(point, rectangleSize))
            .First(rect => !IntersectsWithAny(rect));
    }

    private Rectangle CompactRectangle(Rectangle rectangle)
    {
        while (true)
        {
            var movedDiagonal = TryCompact(ref rectangle, true, true);
            var movedX = TryCompact(ref rectangle, true, false);
            var movedY = TryCompact(ref rectangle, false, true);

            if (!movedDiagonal && !movedX && !movedY)
                return rectangle;
        }
    }

    private bool TryCompact(ref Rectangle rectangle, bool isMovableByX, bool isMovableByY)
    {
        var currentCenter = GetCenter(rectangle);

        var deltaX = isMovableByX ? Center.X - currentCenter.X : 0;
        var deltaY = isMovableByY ? Center.Y - currentCenter.Y : 0;

        var maxSteps = isMovableByX && isMovableByY
            ? Math.Min(Math.Abs(deltaX), Math.Abs(deltaY))
            : Math.Abs(deltaX) + Math.Abs(deltaY);

        var xDirection = Math.Sign(deltaX);
        var yDirection = Math.Sign(deltaY);

        var step = FindMaxStep(rectangle, xDirection, yDirection, maxSteps);
        if (step == 0)
            return false;

        rectangle = MoveRectangle(rectangle, xDirection * step, yDirection * step);
        return true;
    }

    private int FindMaxStep(Rectangle rectangle, int xDirection, int yDirection, int maxSteps)
    {
        if (maxSteps <= 0 || !CanMove(rectangle, xDirection, yDirection))
            return 0;

        if (maxSteps == 1)
            return 1;

        var low = 1;
        var step = 2;

        while (true)
        {
            var candidate = Math.Min(step, maxSteps);
            if (!CanMove(rectangle, xDirection * candidate, yDirection * candidate))
                return BinarySearchMaxStep(rectangle, xDirection, yDirection, low, candidate - 1);

            low = candidate;
            if (candidate == maxSteps)
                return maxSteps;

            step = step > maxSteps / 2 ? maxSteps : step * 2;
        }
    }

    private int BinarySearchMaxStep(Rectangle rectangle, int xDirection, int yDirection, int low, int high)
    {
        while (low < high)
        {
            var mid = low + (high - low + 1) / 2;

            if (CanMove(rectangle, xDirection * mid, yDirection * mid))
                low = mid;
            else
                high = mid - 1;
        }

        return low;
    }

    private bool CanMove(Rectangle rectangle, int dx, int dy)
    {
        var movedRectangle = MoveRectangle(rectangle, dx, dy);
        var sweptRectangle = Rectangle.Union(rectangle, movedRectangle);

        return !IntersectsWithAny(sweptRectangle);
    }

    private static Rectangle MoveRectangle(Rectangle rectangle, int dx, int dy) =>
        new(rectangle.X + dx, rectangle.Y + dy, rectangle.Width, rectangle.Height);

    private IEnumerable<Point> GetRectanglePositions()
    {
        var angle = 0.0;
        Point? previousPoint = null;

        while (true)
        {
            var point = GetSpiralPoint(angle);
            angle += angleStep;

            if (point == previousPoint)
                continue;

            previousPoint = point;
            yield return point;
        }
    }

    private Point GetSpiralPoint(double angle)
    {
        var radius = radiusStep * angle;
        var (sin, cos) = Math.SinCos(angle);

        return new(Center.X + (int)Math.Round(radius * cos),
                   Center.Y + (int)Math.Round(radius * sin));
    }

    private static Rectangle CreateRectangleCenteredAt(Point center, Size size) =>
        new(center.X - size.Width / 2, center.Y - size.Height / 2, size.Width, size.Height);

    private bool IntersectsWithAny(Rectangle rectangle) =>
        placedRectangles.Any(placedRectangle => placedRectangle.IntersectsWith(rectangle));

    private static Point GetCenter(Rectangle rectangle) =>
        new(rectangle.X + rectangle.Width / 2, rectangle.Y + rectangle.Height / 2);

    private static float ValidatePositive(float value, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, paramName);
        return value;
    }

    private static double ValidatePositive(double value, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, paramName);
        return value;
    }
}
