namespace TagsCloudContainer.Core.Frequencies;

public sealed class WordFrequencyCounter : IWordFrequencyCounter
{
    public IReadOnlyList<WordFrequency> Count(IEnumerable<string> words)
    {
        ArgumentNullException.ThrowIfNull(words);

        var counts = new Dictionary<string, int>();
        foreach (var word in words)
            counts[word] = counts.GetValueOrDefault(word) + 1;

        return counts
            .Select(pair => new WordFrequency(pair.Key, pair.Value))
            .OrderByDescending(frequency => frequency.Count)
            .ThenBy(frequency => frequency.Word, StringComparer.Ordinal)
            .ToList();
    }
}
