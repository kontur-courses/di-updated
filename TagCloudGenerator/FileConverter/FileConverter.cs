namespace TagsCloudVisualization;

public class FileConverter : IFileConverter
{
    private readonly FileWordCounter counter;
    private readonly IWordFilter filter;
    private readonly WordFontSizeCalculator wordFontSizeCalculator;

    public FileConverter(FileWordCounter counter, IWordFilter filter, WordFontSizeCalculator wordFontSizeCalculator)
    {
        this.counter = counter;
        this.filter = filter;
        this.wordFontSizeCalculator = wordFontSizeCalculator;
    }

    public Dictionary<string, float> Convert(string filePath)
    {
        var rawCounts = counter.CountWords(filePath, out var totalWords);
        var filteredWords = filter.Filter(rawCounts, totalWords);
        return wordFontSizeCalculator.CalculateFontSizes(filteredWords);
    }
}
