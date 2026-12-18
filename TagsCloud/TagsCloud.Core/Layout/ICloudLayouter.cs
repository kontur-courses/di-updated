using System.Drawing;

namespace TagsCloud.Core.Layout;

public interface ICloudLayouter
{
    Rectangle PutNextRectangle(Size rectangleSize);
}
