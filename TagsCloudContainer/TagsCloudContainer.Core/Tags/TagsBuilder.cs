using TagsCloudContainer.Core.Frequencies;
using TagsCloudContainer.Core.Layout;

namespace TagsCloudContainer.Core.Tags;

public sealed class TagsBuilder
{
    private readonly FontSizeCalculatorSelector fontSizeCalculatorSelector;
    private readonly IWordMeasurer wordMeasurer;
    private readonly CloudLayouterFactorySelector layouterFactorySelector;

    public TagsBuilder(FontSizeCalculatorSelector fontSizeCalculatorSelector, IWordMeasurer wordMeasurer,
        CloudLayouterFactorySelector layouterFactorySelector)
    {
        this.fontSizeCalculatorSelector = fontSizeCalculatorSelector;
        this.wordMeasurer = wordMeasurer;
        this.layouterFactorySelector = layouterFactorySelector;
    }

    public IReadOnlyList<Tag> Build(IReadOnlyList<WordFrequency> words, FontSettings fontSettings,
        LayoutSettings layoutSettings)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentNullException.ThrowIfNull(fontSettings);
        ArgumentNullException.ThrowIfNull(layoutSettings);
        if (words.Count == 0)
            throw new ArgumentException("Can't build tags without words", nameof(words));

        var range = new FrequencyRange(words.Min(word => word.Count), words.Max(word => word.Count));
        var fontSizeCalculator = fontSizeCalculatorSelector.Select(fontSettings.ScaleName);
        var layouter = layouterFactorySelector
            .Select(layoutSettings.AlgorithmName)
            .Create(layoutSettings);

        return words
            .Select(word => CreateTag(word, range, fontSettings, fontSizeCalculator, layouter))
            .ToList();
    }

    private Tag CreateTag(WordFrequency word, FrequencyRange range, FontSettings fontSettings,
        IFontSizeCalculator fontSizeCalculator, ICloudLayouter layouter)
    {
        var fontSize = fontSizeCalculator.Calculate(word.Count, range, fontSettings);
        var size = wordMeasurer.Measure(word.Word, fontSettings.FamilyName, fontSize);
        var bounds = layouter.PutNextRectangle(size);

        return new Tag(word.Word, word.Count, fontSize, bounds);
    }
}
