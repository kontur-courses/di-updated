using TagCloud.Abstractions;
using TagCloud.Abstractions.Generic;

namespace TagCloud.Implementations;

using System.IO;
public class TxtStopWordsProvider(string filePath) 
    : TxtFileProviderBase<IStopWordsProvider>(filePath), IStopWordsProvider
{
    public IEnumerable<string> ReadWords() => ReadLines().ToHashSet();
    
}