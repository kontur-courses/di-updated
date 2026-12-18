using System.Drawing;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering;

public class RadialGradientWordColorer : GradientWordColorer
{
    public override string Name => "radial";

    protected override double? CalculateRatio(PlacedWord word, CloudLayout layout)
    {
        var centerX = layout.BoundingBox.Left + layout.BoundingBox.Width / 2.0;
        var centerY = layout.BoundingBox.Top + layout.BoundingBox.Height / 2.0;
        var maxDistance = layout.Words.Max(w => DistanceToPoint(w.Bounds, centerX, centerY));

        return maxDistance <= 0
            ? null
            : 1.0 - DistanceToPoint(word.Bounds, centerX, centerY) / maxDistance;
    }

    private static double DistanceToPoint(Rectangle bounds, double targetX, double targetY)
    {
        var dx = bounds.Left + bounds.Width / 2.0 - targetX;
        var dy = bounds.Top + bounds.Height / 2.0 - targetY;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}
