using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Layout;

namespace TagsCloudContainer.Tests.Layout;

[TestFixture]
public class CircularCloudLayouterTests
{
    private const int Seed = 2026;
    private const double MinDensity = 0.7;
    private const double MaxCloudCenterOffsetRatio = 0.05;

    private static readonly Point defaultCenter = new(400, 300);
    private static readonly Size minRandomSize = new(10, 10);
    private static readonly Size maxRandomSize = new(100, 60);

    [TestCase(150, 80)]
    public void PutNextRectangle_ShouldPlaceWholeCloudCenterAtCloudCenter_Test(int centerX, int centerY)
    {
        var center = new Point(centerX, centerY);
        var sizes = RandomSizes.Generate(300, minRandomSize, maxRandomSize, Seed);

        var cloudBounds = PutRectangles(CreateLayouter(center), sizes).GetBoundingBox();

        var maxCenterOffset = Math.Min(cloudBounds.Width, cloudBounds.Height) * MaxCloudCenterOffsetRatio;
        cloudBounds
            .GetCenter()
            .GetDistanceTo(center)
            .Should()
            .BeLessThanOrEqualTo(maxCenterOffset);
    }

    [TestCaseSource(nameof(ManyRectanglesCases))]
    public void PutNextRectangle_ShouldPlaceRectanglesWithoutIntersections_Test(IReadOnlyList<Size> sizes)
    {
        var rectangles = PutRectangles(CreateLayouter(defaultCenter), sizes);

        var intersectingPairs = rectangles
            .SelectMany((first, index) => rectangles
                .Skip(index + 1)
                .Where(first.IntersectsWith)
                .Select(second => (first, second)));
        intersectingPairs
            .Should()
            .BeEmpty();
    }

    [TestCaseSource(nameof(ManyRectanglesCases))]
    public void PutNextRectangle_ShouldFormDenseCloud_Test(IReadOnlyList<Size> sizes)
    {
        var rectangles = PutRectangles(CreateLayouter(defaultCenter), sizes);

        rectangles
            .GetDensity(defaultCenter)
            .Should()
            .BeGreaterThanOrEqualTo(MinDensity);
    }

    private static CircularCloudLayouter CreateLayouter(Point center)
    {
        var settings = LayoutSettings.Default;
        return new CircularCloudLayouter(center,
            new UnwindingSpiral(settings.DistanceBetweenTurns, settings.AngleStepRadians));
    }

    private static List<Rectangle> PutRectangles(ICloudLayouter layouter, IEnumerable<Size> sizes)
    {
        return sizes
            .Select(layouter.PutNextRectangle)
            .ToList();
    }

    private static IEnumerable<TestCaseData> ManyRectanglesCases()
    {
        var randomSizes = RandomSizes.Generate(1000, minRandomSize, maxRandomSize, Seed);

        yield return new TestCaseData(Enumerable.Repeat(new Size(20, 20), 200).ToList())
            .SetName("{m}(200 equal squares)");
        yield return new TestCaseData(Enumerable.Repeat(new Size(60, 20), 200).ToList())
            .SetName("{m}(200 equal horizontal rectangles)");
        yield return new TestCaseData(Enumerable.Repeat(new Size(20, 60), 200).ToList())
            .SetName("{m}(200 equal vertical rectangles)");
        yield return new TestCaseData(randomSizes)
            .SetName("{m}(1000 random rectangles)");
        yield return new TestCaseData(randomSizes.OrderByDescending(size => size.Width * size.Height).ToList())
            .SetName("{m}(1000 random rectangles from largest to smallest)");
    }
}
