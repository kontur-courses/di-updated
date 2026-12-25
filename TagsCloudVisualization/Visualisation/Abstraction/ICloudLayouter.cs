using System.Drawing;
using TagsCloudVisualization.WordWorker.Model;

namespace TagsCloudVisualization.Visualisation.Abstraction
{
    public interface ICloudLayouter
    {
            IReadOnlyList<PlacedWord> Layout(IEnumerable<WordFrequency> frequencies);
    }


}
