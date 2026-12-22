using System;
using System.Collections.Generic;
using WordCloudGenerator.Words.Interfaces;

namespace WordCloudGenerator.Words
{
    internal class WordFrequencyCounter : IWordFrequencyCounter
    {
        public IReadOnlyList<Word> Count(IEnumerable<string> words)
        {
            if (words is null)
                throw new ArgumentNullException();

            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var word in words)
            {
                if (string.IsNullOrWhiteSpace(word))
                    continue;
                counts[word] = counts.TryGetValue(word, out var current) ? current + 1 : 1;
            }

            return counts
                .OrderByDescending(kv => kv.Value)
                .ThenBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
                .Select(kv => new Word(kv.Key, kv.Value))
                .ToList();
        }
    }
}