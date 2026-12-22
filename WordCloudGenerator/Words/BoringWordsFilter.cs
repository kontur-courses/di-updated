using System;
using System.Collections.Generic;
using WordCloudGenerator.Words.Interfaces;

namespace WordCloudGenerator.Words
{
    public class BoringWordsFilter : IWordFilter
    {
        private readonly HashSet<string> boringWords;

        public BoringWordsFilter(IEnumerable<string> boringWords)
        {
            this.boringWords = new HashSet<string>(boringWords, StringComparer.OrdinalIgnoreCase);
        }

        public bool ShouldKeep(string word) 
            => !string.IsNullOrWhiteSpace(word) && !boringWords.Contains(word);
    }
}