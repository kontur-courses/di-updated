using System.Drawing;
using TagsCloudVisualization.RectangleTaker.Abstractions;
using TagsCloudVisualization.TakeRectangle.Abstractions;
using TagsCloudVisualization.WordWorker;

namespace TagsCloudVisualization.TakeRectangle
{
    public class CircularCloudLayouter : ICloudLayouter
    {
        private readonly Point center;
        private readonly ISpiral spiral;
        private readonly IPlacementStrategy placement;
        private readonly ICentripetalCompactor compactor;
        private readonly List<Rectangle> placed = new();

        public CircularCloudLayouter(Point center)
            : this(center, new ArchimedeanSpiral(center),
                  new PlacementStrategy(), new CentripetalCompactor())
        {
        }

        public CircularCloudLayouter(
            Point center,
            ISpiral spiral,
            IPlacementStrategy placement,
            ICentripetalCompactor compactor)
        {
            this.center = center;
            this.spiral = spiral;
            this.placement = placement;
            this.compactor = compactor;
        }

        public IDictionary<string, (Rectangle Rect, Font Font)> Layout
            (IEnumerable<WordFrequency> frequencies,
            Font baseFont, Size imageSize)
        {
            throw new NotImplementedException();
        }

        public Rectangle PutNextRectangle(Size rectangleSize)
        {

            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rectangleSize.Width);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rectangleSize.Height);

            var position = placement.FindPosition(rectangleSize, placed, spiral);
            var compacted = compactor.Compact(position, placed, center);

            placed.Add(compacted);
            return compacted;
        }
    }
}