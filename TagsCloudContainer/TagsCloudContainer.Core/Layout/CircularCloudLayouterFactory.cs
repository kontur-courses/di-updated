using System.Drawing;

namespace TagsCloudContainer.Core.Layout;

public sealed class CircularCloudLayouterFactory : ICloudLayouterFactory
{
    public const string Name = "circular";

    public string AlgorithmName => Name;

    public ICloudLayouter Create(LayoutSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var spiral = new UnwindingSpiral(settings.DistanceBetweenTurns, settings.AngleStepRadians);
        return new CircularCloudLayouter(Point.Empty, spiral);
    }
}
