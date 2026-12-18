using System.Drawing;
using AwesomeAssertions;
using FractalPainting.Domain.Layout;

namespace di.Tests;

public class ArchimedeanSpiralTests
{
    [Test]
    public void GetNextCenterPosition_StartsAtGivenCenterByDefault()
    {
        var center = new Point(35, -20);
        var spiral = new ArchimedeanSpiral(center);

        spiral.GetNextCenterPosition().Should().Be(center);
    }

    [Test]
    public void GetNextCenterPosition_AdvancesByConfiguredAngleAndRadius()
    {
        var spiral = new ArchimedeanSpiral(new Point(10, 20),
            angleStepRadians: Math.PI, radiusCoefficient: 2, startRadius: 3);

        spiral.GetNextCenterPosition().Should().Be(new Point(13, 20));
        spiral.GetNextCenterPosition().Should().Be(new Point(1, 20));
        spiral.GetNextCenterPosition().Should().Be(new Point(25, 20));
    }

    [Test]
    public void GetNextCenterPosition_MovesAroundCenterWithIncreasingRadius()
    {
        var spiral = new ArchimedeanSpiral(Point.Empty);

        spiral.GetNextCenterPosition();

        spiral.GetNextCenterPosition().Should().Be(new Point(0, 7));
        spiral.GetNextCenterPosition().Should().Be(new Point(-15, 0));
        spiral.GetNextCenterPosition().Should().Be(new Point(0, -23));
    }
}
