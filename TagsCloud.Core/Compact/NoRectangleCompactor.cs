using SixLabors.ImageSharp;

namespace TagsCloud.Core.Compact;

public class NoRectangleCompactor : IRectangleCompactor
{
    public Rectangle MoveTowardsCenter(Rectangle rectangle, IReadOnlyList<Rectangle> obstacles, Point center)
        => rectangle;
}