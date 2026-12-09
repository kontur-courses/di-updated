namespace TagsCloudVisualization.TextProcessing.Sources;

public interface IWordSource
{
    IEnumerable<string> ReadWords(string path);
}
