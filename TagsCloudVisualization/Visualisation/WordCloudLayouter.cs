using TagsCloudVisualization.RectangleTaker.Abstractions;
using TagsCloudVisualization.Visualisation.Abstraction;
using TagsCloudVisualization.WordWorker.Model;

public sealed class WordCloudLayouter : ICloudLayouter
{
    private readonly Func<IRectanglePlacer> placerFactory;
    private readonly ITextMeasurer measurer;
    private readonly IFontSizeCalculator fontSizeCalculator;

    public WordCloudLayouter(
        Func<IRectanglePlacer> placerFactory,
        ITextMeasurer measurer,
        IFontSizeCalculator fontSizeCalculator)
    {
        this.placerFactory = placerFactory;
        this.measurer = measurer;
        this.fontSizeCalculator = fontSizeCalculator;
    }

    public IReadOnlyList<PlacedWord> Layout(IEnumerable<WordFrequency> frequencies)
    {
        var ordered = frequencies.OrderByDescending(f => f.Frequency).ToList();
        var maxFrequency = ordered.Select(f => f.Frequency).DefaultIfEmpty(1).Max();
        var placer = placerFactory();

        return ordered
            .Select(f => Place(placer, f, maxFrequency))
            .ToList();
    }

    private PlacedWord Place(IRectanglePlacer placer, WordFrequency word, int maxFrequency)
    {
        var fontSize = fontSizeCalculator.Calculate(word.Frequency, maxFrequency);
        var rectangle = placer.PutNextRectangle(measurer.Measure(word.Word, fontSize));
        return new PlacedWord(word.Word, word.Frequency, rectangle, fontSize);
    }
}