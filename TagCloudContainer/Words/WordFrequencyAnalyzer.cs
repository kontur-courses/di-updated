namespace TagCloudContainer;

public class WordFrequencyAnalyzer : IWordFrequencyAnalyzer
{
    public Dictionary<string, int> GetFrequencies(IEnumerable<string> words)
    {
        if (words is null)
            return new Dictionary<string, int>();

        return words.GroupBy(w => w)
            .ToDictionary(g => g.Key, g => g.Count());
    }
}