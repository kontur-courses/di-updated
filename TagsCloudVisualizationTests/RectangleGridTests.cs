using FluentAssertions;
using NUnit.Framework;
using System.Drawing;
using TagsCloudVisualization.Layout;

namespace TagsCloudVisualizationTests;

[TestFixture]
public class RectangleGridTests
{
    [TestCase(0)]
    [TestCase(-1)]
    public void Constructor_InvalidCellSize_Throws(int cellSize)
    {
        Action action = () => new RectangleGrid(cellSize);
        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Test]
    public void Empty_IntersectsAny_ReturnsFalse()
    {
        var grid = new RectangleGrid(10);

        grid.IntersectsAny(new Rectangle(0, 0, 100, 100)).Should().BeFalse();
    }

    [Test]
    public void AddedRectangle_IsDetected()
    {
        var grid = new RectangleGrid(10);
        grid.Add(new Rectangle(0, 0, 20, 20));

        grid.IntersectsAny(new Rectangle(5, 5, 10, 10)).Should().BeTrue();
    }

    [Test]
    public void TouchingRectangles_DoNotIntersect()
    {
        var grid = new RectangleGrid(10);
        grid.Add(new Rectangle(0, 0, 20, 20));

        grid.IntersectsAny(new Rectangle(20, 0, 10, 10)).Should().BeFalse();
    }

    [Test]
    public void NegativeCoordinates_Detected()
    {
        var grid = new RectangleGrid(10);
        grid.Add(new Rectangle(-25, -25, 10, 10));

        grid.IntersectsAny(new Rectangle(-25, -25, 10, 10)).Should().BeTrue();
        grid.IntersectsAny(new Rectangle(-15, -15, 10, 10)).Should().BeFalse();
    }

    [Test]
    public void LargeRectangleAcrossManyCells_Detected()
    {
        var grid = new RectangleGrid(5);
        grid.Add(new Rectangle(0, 0, 100, 100));

        grid.IntersectsAny(new Rectangle(50, 50, 5, 5)).Should().BeTrue();
        grid.IntersectsAny(new Rectangle(200, 200, 5, 5)).Should().BeFalse();
    }
}