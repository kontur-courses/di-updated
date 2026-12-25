using System.Drawing;
using FluentAssertions;
using TagsCloudVisualization.RectangleTaker;
using TagsCloudVisualization.RectangleTaker.Abstractions;
using TagsCloudVisualization.WordWorker.Model;
using TagsCloudTest.Mocks;

namespace TagsCloudTest.VisualisationTests
{
    [TestFixture]
    public class WordCloudLayouterTests
    {
        [Test]
        public void Layout_NoWords_ReturnsEmptyList()
        {
            var layouter = CreateLayouter(new RecordingPlacer());

            layouter.Layout(Array.Empty<WordFrequency>()).Should().BeEmpty();
        }

        [Test]
        public void Layout_ReturnsOnePlacedWordPerInputWord()
        {
            var layouter = CreateLayouter(new RecordingPlacer());

            var result = layouter.Layout(Frequencies(("а", 1), ("б", 2), ("в", 3)));

            result.Select(w => w.Text).Should().BeEquivalentTo("а", "б", "в");
        }

        [Test]
        public void Layout_MostFrequentWordComesFirst()
        {
            var layouter = CreateLayouter(new RecordingPlacer());

            var result = layouter.Layout(Frequencies(("а", 1), ("б", 5), ("в", 3)));

            result.Select(w => w.Text).Should().Equal("б", "в", "а");
        }

        [Test]
        public void Layout_MostFrequentWordIsPutIntoPlacerFirst()
        {
            var placer = new RecordingPlacer();
            var layouter = CreateLayouter(placer);

            layouter.Layout(Frequencies(("а", 1), ("бб", 5)));

            // Заглушка-измеритель: ширина = длина слова * размер шрифта, высота = размер шрифта.
            placer.RequestedSizes[0].Should().Be(new Size(2 * 5, 5));
        }

        [Test]
        public void Layout_RectangleSize_ComesFromTextMeasurer()
        {
            var layouter = CreateLayouter(new RecordingPlacer());

            var word = layouter.Layout(Frequencies(("кот", 4))).Single();

            word.Rect.Size.Should().Be(new Size(3 * 4, 4));
        }

        [Test]
        public void Layout_RectangleLocation_ComesFromPlacer()
        {
            var placer = new RecordingPlacer();
            var layouter = CreateLayouter(placer);

            var result = layouter.Layout(Frequencies(("а", 2), ("б", 1)));

            result.Select(w => w.Rect.Location)
                .Should().Equal(new Point(100, 0), new Point(200, 0));
        }

        [Test]
        public void Layout_FontSize_ComesFromCalculator()
        {
            var layouter = CreateLayouter(new RecordingPlacer());

            var word = layouter.Layout(Frequencies(("кот", 4))).Single();

            word.FontSize.Should().Be(4);
        }

        [Test]
        public void Layout_PassesWordFrequencyToResult()
        {
            var layouter = CreateLayouter(new RecordingPlacer());

            var word = layouter.Layout(Frequencies(("кот", 4))).Single();

            word.Frequency.Should().Be(4);
        }

        [Test]
        public void Layout_PassesMaxFrequencyOfAllWordsToCalculator()
        {
            var calculator = new RecordingFontSizeCalculator();
            var layouter = new WordCloudLayouter(() => new RecordingPlacer(), new StubMeasurer(), calculator);

            layouter.Layout(Frequencies(("а", 1), ("б", 5), ("в", 3)));

            calculator.Calls.Should().OnlyContain(call => call.MaxFrequency == 5);
            calculator.Calls.Select(call => call.Frequency).Should().BeEquivalentTo(new[] { 1, 5, 3 });
        }

        [Test]
        public void Layout_CalledTwice_AsksFactoryForNewPlacerEachTime()
        {
            var created = 0;
            var layouter = new WordCloudLayouter(
                () =>
                {
                    created++;
                    return new RecordingPlacer();
                },
                new StubMeasurer(),
                new IdentityFontSizeCalculator());
            var words = Frequencies(("а", 1));

            layouter.Layout(words);
            layouter.Layout(words);

            created.Should().Be(2);
        }

        [Test]
        public void Layout_CalledTwiceWithRealPlacer_GivesSameResult()
        {
            var layouter = new WordCloudLayouter(
                () => new CircularCloudLayouter(new Point(0, 0)),
                new StubMeasurer(),
                new IdentityFontSizeCalculator());
            var words = Frequencies(("кот", 5), ("пёс", 3), ("дом", 2));

            var first = layouter.Layout(words);
            var second = layouter.Layout(words);

            second.Should().Equal(first);
        }

        [Test]
        public void Layout_ManyWordsWithRealPlacer_RectanglesDoNotIntersect()
        {
            var layouter = new WordCloudLayouter(
                () => new CircularCloudLayouter(new Point(0, 0)),
                new StubMeasurer(),
                new IdentityFontSizeCalculator());
            var words = Enumerable.Range(1, 30)
                .Select(i => new WordFrequency($"слово{i}", 31 - i));

            var rectangles = layouter.Layout(words).Select(w => w.Rect).ToList();

            var intersecting = rectangles
                .SelectMany((first, i) => rectangles.Skip(i + 1), (first, second) => (first, second))
                .Where(pair => pair.first.IntersectsWith(pair.second));
            intersecting.Should().BeEmpty();
        }

        private static WordCloudLayouter CreateLayouter(IRectanglePlacer placer) =>
            new(() => placer, new StubMeasurer(), new IdentityFontSizeCalculator());

        private static List<WordFrequency> Frequencies(params (string Word, int Count)[] items) =>
            items.Select(item => new WordFrequency(item.Word, item.Count)).ToList();

        private sealed class RecordingPlacer : IRectanglePlacer
        {
            public List<Size> RequestedSizes { get; } = new();

            public Rectangle PutNextRectangle(Size rectangleSize)
            {
                RequestedSizes.Add(rectangleSize);
                return new Rectangle(new Point(RequestedSizes.Count * 100, 0), rectangleSize);
            }
        }

    }
}
