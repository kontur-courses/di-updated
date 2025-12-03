using TagCloud.Abstractions;

namespace TagCloud.Implementations;

using System.IO;
public class FileStopWordsProvider(string filePath) : IStopWordsProvider
{
    public IEnumerable<string> GetStopWords()
    {
        var file = File
            .ReadLines(filePath)
            .Select(s => s.Trim().ToLowerInvariant())
            .Where(s => !string.IsNullOrEmpty(s));
        return new HashSet<string>(file);
    }
}
