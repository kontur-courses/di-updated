using System;
using System.Collections.Generic;
using System.Linq;

namespace TagsCloudContainer.Application.Words;

public sealed class WordFrequencyAnalyzer : IWordFrequencyAnalyzer
{
    private readonly IWordNormalizer normalizer;
    private readonly IWordFilter[] filters;

    public WordFrequencyAnalyzer(IWordNormalizer normalizer, IEnumerable<IWordFilter> filters)
    {
        ArgumentNullException.ThrowIfNull(normalizer);
        ArgumentNullException.ThrowIfNull(filters);

        this.normalizer = normalizer;
        this.filters = filters.ToArray();
    }

    public IReadOnlyList<WordFrequency> Analyze(IEnumerable<string> words)
    {
        ArgumentNullException.ThrowIfNull(words);

        return words
            .Select(normalizer.Normalize)
            .Where(IsAllowed)
            .GroupBy(word => word, StringComparer.Ordinal)
            .Select(group => new WordFrequency(group.Key, group.Count()))
            .OrderByDescending(word => word.Frequency)
            .ThenBy(word => word.Word, StringComparer.Ordinal)
            .ToArray();
    }

    private bool IsAllowed(string word)
    {
        return filters.All(filter => filter.IsAllowed(word));
    }
}