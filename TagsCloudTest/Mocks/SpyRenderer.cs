using System.Drawing;
using TagsCloudVisualization.Visualisation.Abstraction;
using TagsCloudVisualization.WordWorker.Model;

namespace TagsCloudTest.Mocks
{
    public sealed class SpyRenderer : IImageRenderer
    {
        public IReadOnlyList<PlacedWord> Words { get; private set; } = Array.Empty<PlacedWord>();

        public Image Render(IReadOnlyList<PlacedWord> words, IColoringStrategy coloring)
        {
            Words = words;
            return new Bitmap(10, 10);
        }
    }
}
