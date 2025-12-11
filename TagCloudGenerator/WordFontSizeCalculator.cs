namespace TagsCloudVisualization;

public class WordFontSizeCalculator
{
    private readonly double minFontSize;
    private readonly double maxFontSize;

    public WordFontSizeCalculator(double minFontSize = 8.0, double maxFontSize = 72.0)
    {
        this.minFontSize = minFontSize;
        this.maxFontSize = maxFontSize;
    }

    public Dictionary<string, float> CalculateFontSizes(Dictionary<string, int> wordFrequencies)
    {
        var maxFrequency = wordFrequencies.Values.Max();
        var result = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);

        foreach (var (word, frequency) in wordFrequencies)
        {
            var normalizedFrequency = (double)frequency / maxFrequency;
            var fontSize = minFontSize + (normalizedFrequency * (maxFontSize - minFontSize));
            result[word] = (float)Math.Round(fontSize, 1);
        }

        return result;
    }
}