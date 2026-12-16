using System.Drawing;

namespace TagsCloudContainer.TagCloudService.Abstractions;

public interface ICircularCloudLayouter
{
    public Rectangle PutNextRectangle(Size rectangleSize);
}
