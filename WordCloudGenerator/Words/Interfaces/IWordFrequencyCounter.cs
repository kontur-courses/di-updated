using System.Collections.Generic;

namespace WordCloudGenerator.Words.Interfaces
{
    public interface IWordFrequencyCounter
    {
        IReadOnlyList<Word> Count(IEnumerable<string> words);
    }
}