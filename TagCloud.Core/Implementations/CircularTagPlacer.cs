using System.Drawing;
using TagCloud.Abstractions;

namespace TagCloud.Implementations;

public class CircularTagPlacer(CircularCloudLayouterBase layouter) : ITagPlacer
{
    public Rectangle PutNextRectangle(Size size) => layouter.PutNextRectangle(size);
    public IReadOnlyCollection<Rectangle> Rectangles => layouter.Rectangles;
}
