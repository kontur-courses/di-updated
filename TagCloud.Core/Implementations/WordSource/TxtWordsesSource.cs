using TagCloud.Abstractions;
using TagCloud.Abstractions.Generic;
using TagCloud.Abstractions.WordsSource;

namespace TagCloud.Implementations;

using System.IO;
public class TxtWordsSource(string filePath) : TxtFileProviderBase<IWordsSource>(filePath), IWordsSource
{
    public IEnumerable<string> ReadWords() => ReadLines();
}