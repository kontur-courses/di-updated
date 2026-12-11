using System.Drawing;

namespace TagsCloudContainer.Core.Layout;

public interface ICloudLayouter
{
    Rectangle PutNextRectangle(Size rectangleSize);
}
