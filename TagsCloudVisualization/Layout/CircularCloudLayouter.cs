using System.Drawing;
using TagsCloudVisualization.Layout.Interfaces;

namespace TagsCloudVisualization.Layout;

public class CircularCloudLayouter
{
    private readonly IRectanglePositionFinder positionFinder;
    private readonly RectangleGrid grid;
    private readonly List<Rectangle> rectangles = new();

    public Point Center { get; }
    public int Indent { get; }
    public IReadOnlyList<Rectangle> CloudRectangles { get; }

    public CircularCloudLayouter(Point center, int indent = 0)
        : this(center, indent, new ArchimedeanSpiral(center), new RectangleGrid(EstimateCellSize(indent)))
    { }

    public CircularCloudLayouter(Point center,
        int indent,
        IRectanglePositionFinder positionFinder,
        RectangleGrid grid)
    {
        if (indent < 0)
            throw new ArgumentOutOfRangeException(nameof(indent), indent, "Indent must be non-negative");

        Center = center;
        Indent = indent;
        this.positionFinder = positionFinder ?? throw new ArgumentNullException(nameof(positionFinder));
        this.grid = grid ?? throw new ArgumentNullException(nameof(grid));
        CloudRectangles = rectangles.AsReadOnly();
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        rectangleSize.EnsureValid();

        var location = positionFinder.GetNextRectanglePosition(rectangleSize, grid);
        var rectangle = new Rectangle(location, rectangleSize);

        rectangles.Add(rectangle);
        grid.Add(Rectangle.Inflate(rectangle, Indent, Indent));
        return rectangle;
    }

    private static int EstimateCellSize(int indent) => Math.Max(32, indent * 2 + 16);
}
