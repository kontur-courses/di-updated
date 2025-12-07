using TagCloud.Abstractions;
using TagCloud.Abstractions.Generic;

namespace TagCloud.Implementations;

using DocumentFormat.OpenXml.Packaging;

public class DocxStopWordsProvider(string filePath)
    : DocxFileProviderBase<IStopWordsProvider>(filePath), IStopWordsProvider
{
    public IEnumerable<string> ReadWords() => ReadParagraphs();
}