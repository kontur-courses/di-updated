using TagCloud.Abstractions;
using TagCloud.Abstractions.Generic;

namespace TagCloud.Implementations;

public class DocxStopWordsProvider(string filePath)
    : DocxFileProviderBase<IStopWordsProvider>(filePath), IStopWordsProvider
{
    public IEnumerable<string> ReadWords()
    {
        return ReadParagraphs();
    }
}