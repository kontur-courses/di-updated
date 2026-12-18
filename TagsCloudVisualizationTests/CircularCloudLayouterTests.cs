using FluentAssertions;
using NUnit.Framework;
using System.Drawing;
using System.Runtime.CompilerServices;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Render;

namespace TagsCloudVisualizationTests;

[TestFixture]
public class CircularCloudLayouterTests
{
    private CircularCloudLayouter layouter = null!;
    private readonly Point center = new(50, 50);

    [SetUp]
    public void Setup() => layouter = new CircularCloudLayouter(center);


    [Test]
    public void PutNextRectangle_ReturnsFirstRectangleInCenter()
    {
        var size = new Size(10, 16);
        var rect = layouter.PutNextRectangle(size);

        (rect.X + rect.Width / 2.0).Should().Be(center.X);
        (rect.Y + rect.Height / 2.0).Should().Be(center.Y);
        rect.Size.Should().Be(size);
    }

    [Test]
    public void PutNextRectangle_WhenSecondRectangle_ReturnsRectangleNotIntersectsWithFirst()
    {
        var rect1 = layouter.PutNextRectangle(new Size(10, 16));
        var rect2 = layouter.PutNextRectangle(new Size(12, 8));

        rect1.IntersectsWith(rect2).Should().BeFalse();
    }

    [Test]
    public void PutNextRectangle_WhenManyRectangles_ReturnsRectanglesNotIntersects()
    {
        var sizes = new[]
        {
            new Size(10, 16),
            new Size(12, 8),
            new Size(6, 6),
            new Size(20, 10),
            new Size(8, 12),
            new Size(2, 2),
            new Size(4, 4)
        };
        var rectangles = sizes.Select(layouter.PutNextRectangle).ToList();

        for (var i = 0; i < rectangles.Count; i++)
            for (var j = i + 1; j < rectangles.Count; j++)
                rectangles[i].IntersectsWith(rectangles[j]).Should().BeFalse();
    }

    [Test]
    public void PutNextRectangle_NewRectangleNearbyToCloud()
    {
        var sizes = new[]
        {
            new Size(10, 16),
            new Size(12, 8),
            new Size(6, 6),
            new Size(20, 10),
            new Size(8, 12),
            new Size(2, 2),
            new Size(4, 4)
        };
        var rects = new List<Rectangle>();

        foreach (var size in sizes)
        {
            var rect = layouter.PutNextRectangle(size);
            if (rects.Count == 0)
            {
                rects.Add(rect);
                continue;
            }

            rects.Should().Contain(
                cloudRect => IsNearbyWithNext(rect, cloudRect),
                "a new rectangle must be adjacent to at least one already placed");
            rects.Add(rect);
        }
    }

    [Test]
    public void PutNextRectangle_ReturnsRectangleWithRequestedSize()
    {
        var sizes = new[]
        {
            new Size(10, 16),
            new Size(12, 8),
            new Size(6, 6),
            new Size(20, 10),
            new Size(8, 12),
            new Size(2, 2),
            new Size(4, 4)
        };

        foreach (var size in sizes)
        {
            var rect = layouter.PutNextRectangle(size);
            rect.Size.Should().Be(size);
        }
    }

    [TestCase(0, 10)]
    [TestCase(10, 0)]
    [TestCase(-1, 10)]
    [TestCase(10, -1)]
    public void PutNextRectangle_WhenInvalidRectangleSize_ThrowArgumentException(int width, int height)
    {
        Action action = () => layouter.PutNextRectangle(new Size(width, height));
        action.Should().Throw<ArgumentException>();
    }

    [Test]
    public void Constructor_WhenNegativeIndent_Throws()
    {
        Action action = () => new CircularCloudLayouter(new Point(0, 0), indent: -1);
        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Test]
    public void Constructor_WhenCustomComponents_Works()
    {
        var grid = new RectangleGrid(16);
        var spiral = new ArchimedeanSpiral(center);
        var custom = new CircularCloudLayouter(center, indent: 0, spiral, grid);

        var rect = custom.PutNextRectangle(new Size(10, 16));

        (rect.X + rect.Width / 2.0).Should().Be(center.X);
        (rect.Y + rect.Height / 2.0).Should().Be(center.Y);
    }

    [Test]
    public void Center_And_Indent_AreExposed()
    {
        var custom = new CircularCloudLayouter(new Point(10, 20), indent: 3);

        custom.Center.Should().Be(new Point(10, 20));
        custom.Indent.Should().Be(3);
    }

    [Test]
    public void CloudRectangles_IsEmpty_AfterConstruction()
    {
        layouter.CloudRectangles.Should().BeEmpty();
    }

    [Test]
    public void CloudRectangles_AccumulatesRectangles()
    {
        layouter.PutNextRectangle(new Size(10, 16));
        layouter.PutNextRectangle(new Size(12, 8));
        layouter.PutNextRectangle(new Size(6, 6));

        layouter.CloudRectangles.Should().HaveCount(3);
    }

    [Test]
    public void CloudRectangles_IsReadOnly()
    {
        layouter.PutNextRectangle(new Size(10, 16));

        layouter.CloudRectangles.Should().BeAssignableTo<IReadOnlyList<Rectangle>>();
        (layouter.CloudRectangles as List<Rectangle>).Should().BeNull();
    }

    private bool IsNearbyWithNext(Rectangle newRect, Rectangle cloudRect)
    {
        var inaccuracy = layouter.Indent + 2;
        var copyNewRect = newRect;
        copyNewRect.Inflate(inaccuracy, inaccuracy);
        return copyNewRect.IntersectsWith(cloudRect);
    }
}