using SixLabors.ImageSharp;

namespace TagsCloud.Core.PlacementPointSource;

public class ArchimedeanSpiral : IPlacementPointSource
{
    private readonly Point _center;
    private readonly double _spiralStep;
    private readonly double _pointSpacing;

    public ArchimedeanSpiral(Point center, double spiralStep = 5, double pointSpacing = 2)
    {
        if (!double.IsFinite(spiralStep) || spiralStep <= 0)
            throw new ArgumentOutOfRangeException(nameof(spiralStep));

        if (!double.IsFinite(pointSpacing) || pointSpacing <= 0)
            throw new ArgumentOutOfRangeException(nameof(pointSpacing));

        this._center = center;
        this._spiralStep = spiralStep;
        this._pointSpacing = pointSpacing;
    }

    /// <summary>
    /// Returns an infinite sequence of points along the spiral, starting at the center.
    /// </summary>
    /// <remarks>
    /// The sequence never ends, so limit it with <c>Take</c>, <c>First</c> or <c>FirstOrDefault</c>.
    /// Calling <c>ToList</c>, <c>Count</c> or <c>Last</c> will hang.
    /// </remarks>
    public IEnumerable<Point> GetPoints()
    {
        var angle = 0.0;
        Point? previousPoint = null;

        while (true)
        {
            var radius = _spiralStep * angle;

            var point = new Point(
                (int)Math.Round(_center.X + radius * Math.Cos(angle)),
                (int)Math.Round(_center.Y + radius * Math.Sin(angle)));

            if (point != previousPoint)
            {
                previousPoint = point;
                yield return point;
            }

            angle += _pointSpacing / Math.Sqrt(
                radius * radius + _spiralStep * _spiralStep);
        }
    }
}