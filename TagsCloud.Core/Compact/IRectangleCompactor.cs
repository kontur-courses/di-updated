using System.Drawing;

namespace TagsCloud.Core.Compact;

public interface IRectangleCompactor
{
    Rectangle MoveTowardsCenter(Rectangle rectangle, IReadOnlyList<Rectangle> obstacles, Point center);
}