using TagCloud.Abstractions.Generic;
using TagCloud.Abstractions.WordsSource;

namespace TagCloud.Implementations;

using DocumentFormat.OpenXml.Packaging;
using Abstractions;

public class DocxWordsSource(string filePath) : DocxFileProviderBase<IWordsSource>(filePath), IWordsSource
{
    public IEnumerable<string> ReadWords() => ReadParagraphs();
}