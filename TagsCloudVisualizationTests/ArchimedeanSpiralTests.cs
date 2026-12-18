using FluentAssertions;
using NUnit.Framework;
using System.Drawing;
using TagsCloudVisualization.Layout;

namespace TagsCloudVisualizationTests;

[TestFixture]
public class ArchimedeanSpiralTests
{
    private readonly Point center = new(50, 50);

    [Test]
    public void GetNextRectanglePosition_FirstCall_ReturnsCenterPosition()
    {
        var spiral = new ArchimedeanSpiral(center);
        var grid = new RectangleGrid(32);
        var size = new Size(10, 16);

        var position = spiral.GetNextRectanglePosition(size, grid);

        var rect = new Rectangle(position, size);
        (rect.X + rect.Width / 2.0).Should().Be(center.X);
        (rect.Y + rect.Height / 2.0).Should().Be(center.Y);
    }

    [Test]
    public void GetNextRectanglePosition_WhenCenterBlocked_ReturnsFreePosition()
    {
        var spiral = new ArchimedeanSpiral(center);
        var grid = new RectangleGrid(32);
        grid.Add(new Rectangle(center.X - 10, center.Y - 10, 20, 20));

        var size = new Size(10, 10);
        var position = spiral.GetNextRectanglePosition(size, grid);

        grid.IntersectsAny(new Rectangle(position, size)).Should().BeFalse();
    }

    [Test]
    public void GetNextRectanglePosition_MultipleCalls_DoNotReturnSamePosition()
    {
        var spiral = new ArchimedeanSpiral(center);
        var grid = new RectangleGrid(32);
        var size = new Size(10, 10);

        var first = spiral.GetNextRectanglePosition(size, grid);
        grid.Add(new Rectangle(first, size));

        var second = spiral.GetNextRectanglePosition(size, grid);

        first.Should().NotBe(second);
        grid.IntersectsAny(new Rectangle(second, size)).Should().BeFalse();
    }
}