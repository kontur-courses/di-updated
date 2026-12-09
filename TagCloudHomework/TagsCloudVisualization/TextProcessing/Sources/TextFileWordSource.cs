namespace TagsCloudVisualization.TextProcessing.Sources;

public sealed class TextFileWordSource : IWordSource
{
    public IEnumerable<string> ReadWords(string path) => File.ReadLines(path);
}
