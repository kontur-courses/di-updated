using System.Drawing;

namespace TagsCloudContainer.Abstractions;

public interface ICircularCloudLayouter
{
    public Rectangle PutNextRectangle(Size rectangleSize);
}
