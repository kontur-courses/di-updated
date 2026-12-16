using System.Drawing;
using TagsCloudVisualization.Visualisation.Abstraction;

namespace TagsCloudTest.Mocks
{
    internal sealed class StubMeasurer : ITextMeasurer
    {
        public Size Measure(string text, float fontSize) =>
            new(text.Length * (int)fontSize, (int)fontSize);
    }
}
