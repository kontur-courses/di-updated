using System.Drawing;
using AwesomeAssertions;
using FractalPainting.Domain.Layout;

namespace di.Tests;

public class CircularCloudLayouterTests
{
    [Test]
    public void PutNextRectangle_CentersFirstRectangleAtGivenPoint()
    {
        var layouter = new CircularCloudLayouter(new Point(100, 50));

        var rectangle = layouter.PutNextRectangle(new Size(30, 12));

        rectangle.Should().Be(new Rectangle(85, 44, 30, 12));
    }

    [Test]
    public void PutNextRectangle_PreservesSizesAndAvoidsAllPreviousRectangles()
    {
        var layouter = new CircularCloudLayouter(Point.Empty);
        var placed = new List<Rectangle>();
        Size[] sizes = [new(50, 20), new(30, 45), new(17, 13), new(100, 30), new(15, 60)];

        foreach (var size in sizes)
        {
            var rectangle = layouter.PutNextRectangle(size);

            rectangle.Size.Should().Be(size);
            placed.Should().NotContain(previous => previous.IntersectsWith(rectangle));
            placed.Add(rectangle);
        }
    }

    [Test]
    public void PutNextRectangle_RejectsNonPositiveDimensions()
    {
        var layouter = new CircularCloudLayouter(Point.Empty);

        Assert.Throws<ArgumentOutOfRangeException>(() => layouter.PutNextRectangle(new Size(0, 10)));
        Assert.Throws<ArgumentOutOfRangeException>(() => layouter.PutNextRectangle(new Size(10, -1)));
    }
}
