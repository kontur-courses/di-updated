using System.Drawing;

namespace TagCloud.Abstractions;

public interface ITagPlacer
{
    Rectangle PutNextRectangle(Size size);
    IReadOnlyCollection<Rectangle> Rectangles { get; }
}