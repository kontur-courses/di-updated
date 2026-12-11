namespace FractalPainting.Abstractions;

public interface IWordStatisticsProvider
{
    IReadOnlyDictionary<string, int> GetWordFrequencies(IEnumerable<string> words);

    IReadOnlyList<KeyValuePair<string, int>> GetTopWords(
        IEnumerable<string> words,
        int count);
}