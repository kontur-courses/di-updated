using System.Drawing;
using FluentAssertions;
using TagsCloud.Core.Layout;

namespace TagsCloud.Tests.Layout;

[TestFixture]
public class CircularCloudLayouterTests
{
    private const double MinFillRatio = 0.5;
    private const double MinAspectRatio = 0.75;
    private const double MaxAspectRatio = 1.35;
    private const double MaxCenterOffsetRatio = 0.15;

    [TestCase(0f, 0.1)]
    [TestCase(-1f, 0.1)]
    [TestCase(1f, 0d)]
    [TestCase(1f, -0.1)]
    public void Constructor_ShouldThrowArgumentOutOfRangeException_WhenSpiralParametersNotPositive(
        float radiusStep,
        double angleStep)
    {
        var action = () => new CircularCloudLayouter(Point.Empty, radiusStep, angleStep);

        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    [TestCase(0, 10)]
    [TestCase(10, 0)]
    [TestCase(-5, 10)]
    [TestCase(10, -5)]
    public void PutNextRectangle_ShouldThrowArgumentOutOfRangeException_WhenSizeNotPositive(int width, int height)
    {
        var layouter = new CircularCloudLayouter(Point.Empty);

        var action = () => layouter.PutNextRectangle(new Size(width, height));

        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Test]
    public void PutNextRectangle_ShouldPlaceFirstRectangleCenteredAtSpecifiedCenter()
    {
        var center = new Point(100, -50);
        var layouter = new CircularCloudLayouter(center);

        var rect = layouter.PutNextRectangle(new Size(40, 20));

        rect.Should().Be(new Rectangle(80, -60, 40, 20));
    }

    [Test]
    public void PutNextRectangle_ShouldPlaceSecondRectangleAdjacentToFirst()
    {
        var layouter = new CircularCloudLayouter();
        var first = layouter.PutNextRectangle(new Size(20, 40));
        var second = layouter.PutNextRectangle(new Size(30, 10));

        var gapX = Math.Max(0, Math.Max(first.Left - second.Right, second.Left - first.Right));
        var gapY = Math.Max(0, Math.Max(first.Top - second.Bottom, second.Top - first.Bottom));

        first.IntersectsWith(second).Should().BeFalse();
        Math.Max(gapX, gapY).Should().Be(0);
    }

    [Test]
    public void PutNextRectangle_ShouldPlaceMultipleRectanglesWithoutIntersectionsAndPreserveSizes()
    {
        var layouter = new CircularCloudLayouter(Point.Empty);
        var sizes = GenerateRandomSizes(60, 60, 20, 120, 14, 48, seed: 42);

        var placed = sizes.Select(layouter.PutNextRectangle).ToList();

        placed.Select(r => r.Size).Should().Equal(sizes);
        HasAnyIntersections(placed).Should().BeFalse();
    }

    [Test]
    public void PutNextRectangle_ShouldFormCompactCircularLayout()
    {
        var center = new Point(250, 250);
        var layouter = new CircularCloudLayouter(center);
        var sizes = GenerateRandomSizes(80, 80, 30, 90, 18, 40, seed: 123);

        var rectangles = sizes.Select(layouter.PutNextRectangle).ToList();

        var rectanglesArea = GetTotalArea(rectangles);
        var maxRadius = GetMaxCircleRadius(rectangles, center);
        var enclosingCircleArea = Math.PI * maxRadius * maxRadius;

        var density = rectanglesArea / enclosingCircleArea;
        density.Should().BeGreaterThanOrEqualTo(MinFillRatio);
    }

    [TestCaseSource(nameof(GetRandomSmallRectSizes))]
    public void PutNextRectangle_ShouldFormCloudWithAspectRatioCloseToOne(IReadOnlyList<Size> sizes)
    {
        var layouter = new CircularCloudLayouter();
        var rectangles = sizes.Select(layouter.PutNextRectangle).ToList();

        var boundingBox = GetCloudBox(rectangles);
        var aspectRatio = (double)boundingBox.Width / boundingBox.Height;

        aspectRatio.Should().BeInRange(MinAspectRatio, MaxAspectRatio);
    }

    [TestCaseSource(nameof(GetRandomSmallRectSizes))]
    public void PutNextRectangle_ShouldCenterCloudAroundGivenPoint(IReadOnlyList<Size> sizes)
    {
        var center = new Point(300, -200);
        var layouter = new CircularCloudLayouter(center);

        var rectangles = sizes.Select(layouter.PutNextRectangle).ToList();

        var boundingBox = GetCloudBox(rectangles);
        var actualCenter = GetCenter(boundingBox);
        var maxAllowedOffset = Math.Min(boundingBox.Width, boundingBox.Height) * MaxCenterOffsetRatio;

        GetDistanceBetween(actualCenter, center).Should().BeLessThanOrEqualTo(maxAllowedOffset);
    }

    [TestCaseSource(nameof(GetRandomLargeRectSizes))]
    public void PutNextRectangle_ShouldPackLargeRectanglesTightlyAndWithoutIntersections(IReadOnlyList<Size> sizes)
    {
        var layouter = new CircularCloudLayouter();
        var rectangles = sizes.Select(layouter.PutNextRectangle).ToList();

        HasAnyIntersections(rectangles).Should().BeFalse();
        var fillRatio = GetTotalArea(rectangles) / (Math.PI * Math.Pow(GetMaxCircleRadius(rectangles, layouter.Center), 2));
        fillRatio.Should().BeGreaterThanOrEqualTo(MinFillRatio);

        var boundingBox = GetCloudBox(rectangles);
        var aspectRatio = (double)boundingBox.Width / boundingBox.Height;
        aspectRatio.Should().BeInRange(MinAspectRatio, MaxAspectRatio);
    }

    [TestCaseSource(nameof(GetRandomMixedRectSizes))]
    public void PutNextRectangle_ShouldNotIntersect_WhenMixingLargeAndSmallRectangles(IReadOnlyList<Size> sizes)
    {
        var layouter = new CircularCloudLayouter();
        var rectangles = sizes.Select(layouter.PutNextRectangle).ToList();

        HasAnyIntersections(rectangles).Should().BeFalse();
        rectangles.Select(r => r.Size).Should().Equal(sizes);
    }

    private static IEnumerable<TestCaseData> GetRandomLargeRectSizes() =>
        GetRandomRectSizes(10, 50, 500, 2000);

    private static IEnumerable<TestCaseData> GetRandomMixedRectSizes() =>
        GetRandomRectSizes(20, 100, 10, 1000);

    private static IEnumerable<TestCaseData> GetRandomSmallRectSizes() =>
        GetRandomRectSizes(10, 50, 10, 100);

    private static IEnumerable<TestCaseData> GetRandomRectSizes(int minCount, int maxCount, int minSize, int maxSize)
    {
        var sizes = GenerateRandomSizes(minCount, maxCount, minSize, maxSize, minSize, maxSize, seed: 452);
        yield return new TestCaseData(sizes).SetName("RandomRectSizesFor_{m}");
    }

    private static List<Size> GenerateRandomSizes(
        int minCount,
        int maxCount,
        int minWidth,
        int maxWidth,
        int minHeight,
        int maxHeight,
        int seed)
    {
        var rnd = new Random(seed);
        var count = minCount == maxCount ? minCount : rnd.Next(minCount, maxCount);
        var sizes = new List<Size>(count);

        for (var i = 0; i < count; i++)
            sizes.Add(new(rnd.Next(minWidth, maxWidth), rnd.Next(minHeight, maxHeight)));

        return sizes;
    }

    private static bool HasAnyIntersections(List<Rectangle> rectangles) =>
        Enumerable.Range(0, rectangles.Count)
            .Any(i => rectangles.Skip(i + 1)
                .Any(other => rectangles[i].IntersectsWith(other)));

    private static Rectangle GetCloudBox(IReadOnlyCollection<Rectangle> rectangles) =>
        Rectangle.FromLTRB(
            rectangles.Min(r => r.Left),
            rectangles.Min(r => r.Top),
            rectangles.Max(r => r.Right),
            rectangles.Max(r => r.Bottom));

    private static double GetMaxCircleRadius(IEnumerable<Rectangle> rectangles, Point center) =>
        rectangles.SelectMany(GetCorners)
            .Max(corner => GetDistanceBetween(corner, center));

    private static double GetTotalArea(IEnumerable<Rectangle> rectangles) =>
        rectangles.Sum(r => (double)r.Width * r.Height);

    private static Point GetCenter(Rectangle rect) =>
        new(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);

    private static double GetDistanceBetween(Point a, Point b)
    {
        var dx = (double)a.X - b.X;
        var dy = (double)a.Y - b.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    private static IEnumerable<Point> GetCorners(Rectangle rect)
    {
        yield return new Point(rect.Left, rect.Top);
        yield return new Point(rect.Right, rect.Top);
        yield return new Point(rect.Left, rect.Bottom);
        yield return new Point(rect.Right, rect.Bottom);
    }
}
