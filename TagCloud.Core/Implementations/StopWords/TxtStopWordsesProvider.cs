using TagCloud.Abstractions;
using TagCloud.Abstractions.Generic;

namespace TagCloud.Implementations;

public class TxtStopWordsProvider(string filePath)
    : TxtFileProviderBase(filePath), IStopWordsProvider
{
    public IEnumerable<string> ReadWords()
    {
        return ReadLines().ToHashSet();
    }
}