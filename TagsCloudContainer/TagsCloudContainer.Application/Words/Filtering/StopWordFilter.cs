using System;
using System.Collections.Generic;
using System.Linq;

namespace TagsCloudContainer.Application.Words.Filtering;

public sealed class StopWordFilter : IWordFilter
{
    private readonly HashSet<string> stopWords;

    public StopWordFilter(IEnumerable<string> stopWords, IWordNormalizer normalizer)
    {
        ArgumentNullException.ThrowIfNull(stopWords);
        ArgumentNullException.ThrowIfNull(normalizer);

        this.stopWords = stopWords
            .Select(normalizer.Normalize)
            .Where(word => !string.IsNullOrWhiteSpace(word))
            .ToHashSet(StringComparer.Ordinal);
    }

    public bool IsAllowed(string word)
    {
        return !stopWords.Contains(word);
    }
}