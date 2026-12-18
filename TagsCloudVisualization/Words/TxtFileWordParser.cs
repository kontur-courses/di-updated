using TagsCloudVisualization.Words.Interfaces;

namespace TagsCloudVisualization.Words;

public class TxtFileWordParser : IWordParser
{
    public IEnumerable<string> Parse(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Path must not be empty", nameof(path));

        return File.ReadLines(path)
            .Select(line => line.Trim().ToLowerInvariant())
            .Where(line => line.Length > 0);
    }
}