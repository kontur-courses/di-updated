using System.Drawing;

namespace TagsCloudContainer.Core.Layout;

public sealed class UnwindingSpiral
{
    private const double FullTurnAngle = 2 * Math.PI;

    private readonly double distanceBetweenTurns;
    private readonly double angleStepRadians;

    public UnwindingSpiral(double distanceBetweenTurns, double angleStepRadians)
    {
        if (!double.IsFinite(distanceBetweenTurns) || distanceBetweenTurns <= 0)
            throw new ArgumentOutOfRangeException(nameof(distanceBetweenTurns), distanceBetweenTurns,
                "Distance between turns must be positive finite number");
        if (!double.IsFinite(angleStepRadians) || angleStepRadians <= 0)
            throw new ArgumentOutOfRangeException(nameof(angleStepRadians), angleStepRadians,
                "Angle step must be positive finite number");

        this.distanceBetweenTurns = distanceBetweenTurns;
        this.angleStepRadians = angleStepRadians;
    }

    public IEnumerable<Point> GeneratePoints(Point center)
    {
        for (var pointIndex = 0; ; pointIndex++)
            yield return GetPoint(center, pointIndex * angleStepRadians);
    }

    private Point GetPoint(Point center, double angle)
    {
        var radius = distanceBetweenTurns * angle / FullTurnAngle;
        var offset = new Size(
            (int)Math.Round(radius * Math.Cos(angle)),
            (int)Math.Round(radius * Math.Sin(angle)));
        return center + offset;
    }
}
