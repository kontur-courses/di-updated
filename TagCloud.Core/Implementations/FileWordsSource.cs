using TagCloud.Abstractions;

namespace TagCloud.Implementations;

using System.IO;
public class FileWordsSource(string filePath) : IWordsSource
{
    public IEnumerable<string> ReadWords()
    {
        foreach (var line in File.ReadLines(filePath))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }
            yield return line.Trim();
        }
    }
}
