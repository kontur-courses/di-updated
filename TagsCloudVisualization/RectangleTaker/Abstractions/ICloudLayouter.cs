using System.Drawing;
using TagsCloudVisualization.WordWorker.Model;

namespace TagsCloudVisualization.RectangleTaker.Abstractions
{
    public interface ICloudLayouter
    {
            IReadOnlyList<PlacedWord> Layout(
            IEnumerable<WordFrequency> frequencies,
            Font baseFont,
            Size imageSize);
    }


}
