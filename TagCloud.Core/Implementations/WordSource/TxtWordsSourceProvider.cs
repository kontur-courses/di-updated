using TagCloud.Abstractions;
using TagCloud.Abstractions.Generic;
using TagCloud.Abstractions.WordsSource;

namespace TagCloud.Implementations;

public class TxtWordsSourceProvider : 
    IWordsProvider<IWordsSource>
{
    public bool CanHandle(string filePath) 
        => Path.GetExtension(filePath).Equals(".txt", StringComparison.OrdinalIgnoreCase);

    public IWordsSource Create(string filePath) => new TxtWordsSource(filePath);
}
