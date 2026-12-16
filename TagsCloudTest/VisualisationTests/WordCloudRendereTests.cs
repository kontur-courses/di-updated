using System.Drawing;
using FluentAssertions;
using TagsCloudVisualization.Visualisation;
using TagsCloudVisualization.Visualisation.Abstraction;
using TagsCloudVisualization.Visualisation.Strategy;
using TagsCloudVisualization.WordWorker.Model;
using TagsCloudTest.Mocks;

namespace TagsCloudTest.VisualisationTests
{
    [TestFixture]
    public class WordCloudRendererTests
    {
        private static readonly Size ImageSize = new(300, 200);
        private static readonly int BackgroundArgb = Color.White.ToArgb();

        private WordCloudRenderer renderer = null!;

        [SetUp]
        public void CreateRenderer() =>
            renderer = new WordCloudRenderer(TestSettings.Create(ImageSize));

        [Test]
        public void Render_ImageSize_EqualsSettings()
        {
            using var image = renderer.Render(new List<PlacedWord>(), Black());

            image.Size.Should().Be(ImageSize);
        }

        [Test]
        public void Render_NoWords_FillsWholeImageWithBackground()
        {
            using var image = renderer.Render(new List<PlacedWord>(), Black());

            NonBackgroundPixels((Bitmap)image, new Rectangle(Point.Empty, ImageSize))
                .Should().BeEmpty();
        }

        [Test]
        public void Render_Word_IsDrawnInsideItsRectangle()
        {
            var rect = new Rectangle(100, 80, 120, 60);
            var words = new List<PlacedWord> { new("WWW", 1, rect, 40) };

            using var image = renderer.Render(words, Black());

            NonBackgroundPixels((Bitmap)image, rect).Should().NotBeEmpty();
        }

        [Test]
        public void Render_Word_DoesNotTouchAreaFarFromIt()
        {
            var rect = new Rectangle(100, 80, 120, 60);
            var words = new List<PlacedWord> { new("WWW", 1, rect, 40) };

            using var image = renderer.Render(words, Black());

            NonBackgroundPixels((Bitmap)image, new Rectangle(0, 0, 90, 70)).Should().BeEmpty();
        }

        [Test]
        public void Render_Word_IsDrawnWithColorFromStrategy()
        {
            var rect = new Rectangle(20, 20, 200, 80);
            var words = new List<PlacedWord> { new("WWW", 1, rect, 48) };

            using var image = renderer.Render(words, new MonochromColoringStrategy(Color.Red));

            NonBackgroundPixels((Bitmap)image, rect)
                .Should().Contain(pixel => pixel.R > 200 && pixel.G < 60 && pixel.B < 60);
        }

        [Test]
        public void Render_AskesStrategyWithWordFrequencyAndMaxFrequency()
        {
            var coloring = new RecordingColoringStrategy();
            var words = new List<PlacedWord>
            {
                new("big", 7, new Rectangle(10, 10, 100, 40), 30),
                new("small", 2, new Rectangle(10, 100, 100, 40), 12)
            };

            using var image = renderer.Render(words, coloring);

            coloring.Calls.Should().BeEquivalentTo(new[]
            {
                ("big", 7, 7),
                ("small", 2, 7)
            });
        }

        [Test]
        public void Render_WordOutsideImage_DoesNotThrow()
        {
            var words = new List<PlacedWord> { new("кот", 1, new Rectangle(-500, -500, 100, 40), 20) };

            Action render = () => renderer.Render(words, Black()).Dispose();

            render.Should().NotThrow();
        }

        private static IColoringStrategy Black() => new MonochromColoringStrategy(Color.Black);

        private static List<Color> NonBackgroundPixels(Bitmap bitmap, Rectangle area)
        {
            area.Intersect(new Rectangle(Point.Empty, bitmap.Size));
            var pixels = new List<Color>();

            for (var y = area.Top; y < area.Bottom; y++)
                for (var x = area.Left; x < area.Right; x++)
                {
                    var pixel = bitmap.GetPixel(x, y);
                    if (pixel.ToArgb() != BackgroundArgb)
                        pixels.Add(pixel);
                }

            return pixels;
        }


    }
}