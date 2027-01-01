using System.Drawing;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering.Colorers;

public class RadialGradientWordColorer : GradientWordColorer
{
    public const string StrategyName = "radial";

    public override string Name => StrategyName;

    protected override IReadOnlyList<Color> GetColors(
        CloudLayout layout,
        CloudGenerationSettings settings,
        Color secondaryColor)
    {
        var centerX = layout.BoundingBox.Left + layout.BoundingBox.Width / 2.0;
        var centerY = layout.BoundingBox.Top + layout.BoundingBox.Height / 2.0;
        var distances = new double[layout.Words.Count];
        var maxDistance = 0.0;

        for (var i = 0; i < layout.Words.Count; i++)
        {
            var distance = DistanceToPoint(layout.Words[i].Bounds, centerX, centerY);
            distances[i] = distance;
            if (distance > maxDistance)
                maxDistance = distance;
        }

        var colors = new Color[layout.Words.Count];
        if (maxDistance <= 0)
        {
            Array.Fill(colors, settings.ForegroundColor);
            return colors;
        }

        for (var i = 0; i < layout.Words.Count; i++)
        {
            var ratio = 1.0 - distances[i] / maxDistance;
            colors[i] = ColoringHelpers.Interpolate(secondaryColor, settings.ForegroundColor, ratio);
        }

        return colors;
    }

    private static double DistanceToPoint(Rectangle bounds, double targetX, double targetY)
    {
        var dx = bounds.Left + bounds.Width / 2.0 - targetX;
        var dy = bounds.Top + bounds.Height / 2.0 - targetY;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}
