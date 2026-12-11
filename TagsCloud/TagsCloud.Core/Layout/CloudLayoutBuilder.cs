using System.Drawing;
using TagsCloud.Core.Common;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Layout;

public class CloudLayoutBuilder(
    IEnumerable<ILayouterFactory> layouterFactories,
    ITextMeasurer textMeasurer) : ICloudLayoutBuilder
{
    private readonly StrategyRegistry<ILayouterFactory> factories = TagsCloudRegistries.CreateLayouters(layouterFactories);
    private readonly ITextMeasurer textMeasurer =
        textMeasurer ?? throw new ArgumentNullException(nameof(textMeasurer));

    public CloudLayout Build(IReadOnlyList<WeightedWord> words, CloudGenerationSettings settings)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentException.ThrowIfNullOrWhiteSpace(settings.Algorithm);
        ArgumentOutOfRangeException.ThrowIfNegative(settings.WordPadding);

        var factory = factories.Resolve(settings.Algorithm);

        if (words.Count == 0)
            return new CloudLayout([], Rectangle.Empty);

        var layouter = factory.Create(settings);
        var placedWords = new List<PlacedWord>(words.Count);

        foreach (var word in words)
        {
            var measured = textMeasurer.Measure(word.Word, settings.FontFamily, word.FontSize);
            var paddedSize = new Size(
                Math.Max(1, measured.Width) + settings.WordPadding * 2,
                Math.Max(1, measured.Height) + settings.WordPadding * 2);

            var bounds = layouter.PutNextRectangle(paddedSize);
            placedWords.Add(new PlacedWord(word.Word, word.Frequency, word.FontSize, bounds));
        }

        var boundingBox = placedWords
            .Skip(1)
            .Aggregate(placedWords[0].Bounds, (acc, placed) => Rectangle.Union(acc, placed.Bounds));

        return new CloudLayout(placedWords, boundingBox);
    }
}
