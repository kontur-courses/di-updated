using System.Drawing;

namespace TagCloudContainer;

public interface ICloudLayouter
{
    Rectangle PutNextRectangle(Size rectangleSize);
}