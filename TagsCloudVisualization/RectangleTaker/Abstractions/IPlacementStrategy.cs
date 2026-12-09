using System.Drawing;

namespace TagsCloudVisualization.TakeRectangle.Abstractions
{
    public interface IPlacementStrategy
    {
        public Rectangle FindPosition(
            Size size,
            List<Rectangle> placed,
            ISpiral spiral);
    }
}
