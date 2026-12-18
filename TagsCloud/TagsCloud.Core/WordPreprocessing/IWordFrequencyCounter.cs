using TagsCloud.Core.Models;

namespace TagsCloud.Core.WordPreprocessing;

public interface IWordFrequencyCounter
{
    IReadOnlyList<WordFrequency> Count(IEnumerable<WordToken> tokens);
}
