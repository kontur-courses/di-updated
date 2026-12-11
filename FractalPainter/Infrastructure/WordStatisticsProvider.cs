using FractalPainting.Abstractions;

namespace FractalPainting.Infrastructure;

public class WordStatisticsProvider : IWordStatisticsProvider
{
    public IReadOnlyDictionary<string, int> GetWordFrequencies(IEnumerable<string> words)
    {
        return words
            .GroupBy(word => word)
            .ToDictionary(group => group.Key, group => group.Count());
    }

    public IReadOnlyList<KeyValuePair<string, int>> GetTopWords(
        IEnumerable<string> words, int count)
    {
        return GetWordFrequencies(words)
            .OrderByDescending(pair => pair.Value)
            .ThenBy(pair => pair.Key)
            .Take(count)
            .ToList();
    }
}