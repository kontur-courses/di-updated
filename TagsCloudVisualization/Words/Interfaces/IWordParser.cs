namespace TagsCloudVisualization.Words.Interfaces;

public interface IWordParser
{
    IEnumerable<string> Parse(string path);
}