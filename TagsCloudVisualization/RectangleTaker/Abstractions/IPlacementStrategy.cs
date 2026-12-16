using System.Drawing;

namespace TagsCloudVisualization.RectangleTaker.Abstractions
{
    public interface IPlacementStrategy
    {
        public Rectangle FindPosition(
            Size size,
            List<Rectangle> placed,
            ISpiral spiral);
    }
}
