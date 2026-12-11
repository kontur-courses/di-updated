using System;
using System.Collections.Generic;
using WordCloudGenerator.Words.Interfaces;

namespace WordCloudGenerator.Words
{
    internal class BoringWordsFilter : IWordFilter
    {
        private readonly HashSet<string> boringWords;

        public BoringWordsFilter(IEnumerable<string> boringWords)
        {
            this.boringWords = new HashSet<string>(boringWords, StringComparer.OrdinalIgnoreCase);
        }

        public bool ShouldKeep(string word)
        {
            throw new NotImplementedException();
        }
    }
}