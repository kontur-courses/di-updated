using System.Drawing;

namespace TagsCloudVisualization.Visualisation.Abstraction
{
    public interface ITextMeasurer
    {
        Size Measure(string text, float fontSize);
    }
}
