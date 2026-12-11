using System;
using System.Collections.Generic;
using WordCloudGenerator.Words.Interfaces;

namespace WordCloudGenerator.Words
{
    internal class WordFrequencyCounter : IWordFrequencyCounter
    {
        public IReadOnlyList<Word> Count(IEnumerable<string> words)
        {
            throw new NotImplementedException();
        }
    }
}