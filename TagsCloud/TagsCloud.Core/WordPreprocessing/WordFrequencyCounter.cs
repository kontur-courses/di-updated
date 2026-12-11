using TagsCloud.Core.Models;

namespace TagsCloud.Core.WordPreprocessing;

public class WordFrequencyCounter : IWordFrequencyCounter
{
    public IReadOnlyList<WordFrequency> Count(IEnumerable<WordToken> tokens)
    {
        ArgumentNullException.ThrowIfNull(tokens);

        return tokens
            .GroupBy(token => token.Value, StringComparer.Ordinal)
            .Select(group => new WordFrequency(group.Key, group.Count()))
            .OrderByDescending(entry => entry.Count)
            .ThenBy(entry => entry.Word, StringComparer.Ordinal)
            .ToList();
    }
}
