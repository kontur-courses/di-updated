using System.Drawing;

namespace TagsCloud.Core.Layout;

public interface IRectangleCompactor
{
    Rectangle MoveTowardsCenter(Rectangle rectangle, IReadOnlyList<Rectangle> obstacles, Point center);
}