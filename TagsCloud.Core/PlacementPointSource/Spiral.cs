using SixLabors.ImageSharp;

namespace TagsCloud.Core.PlacementPointSource;

public abstract class Spiral : IPlacementPointSource
{
    protected Point Center { get; }
    protected double SpiralStep { get; }
    protected double PointSpacing { get; }

    protected Spiral(Point center, double spiralStep, double pointSpacing)
    {
        if (!double.IsFinite(spiralStep) || spiralStep <= 0)
            throw new ArgumentOutOfRangeException(nameof(spiralStep));

        if (!double.IsFinite(pointSpacing) || pointSpacing <= 0)
            throw new ArgumentOutOfRangeException(nameof(pointSpacing));

        Center = center;
        SpiralStep = spiralStep;
        PointSpacing = pointSpacing;
    }

    public IEnumerable<Point> GetPoints()
    {
        var angle = 0.0;
        Point? previousPoint = null;

        while (true)
        {
            var (x, y) = GetPosition(angle);

            var point = new Point(
                (int)Math.Round(Center.X + x),
                (int)Math.Round(Center.Y + y));

            if (point != previousPoint)
            {
                previousPoint = point;
                yield return point;
            }

            angle += GetAngleStep(angle);
        }
    }

    protected abstract (double X, double Y) GetPosition(double angle);

    protected virtual double GetAngleStep(double angle)
    {
        const double delta = 0.0001;

        var current = GetPosition(angle);
        var next = GetPosition(angle + delta);

        var dx = (next.X - current.X) / delta;
        var dy = (next.Y - current.Y) / delta;

        var speed = Math.Sqrt(dx * dx + dy * dy);

        return Math.Min(0.1, PointSpacing / Math.Max(speed, 1e-8));
    }
}
