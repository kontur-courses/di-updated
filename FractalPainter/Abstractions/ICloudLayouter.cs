using System.Drawing;

namespace FractalPainting.Abstractions;

public interface ICloudLayouter
{
    public Rectangle PutNextRectangle(Size rectangleSize);
}