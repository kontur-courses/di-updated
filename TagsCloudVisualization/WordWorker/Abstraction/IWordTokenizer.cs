namespace TagsCloudVisualization.WordWorker.Abstraction;

public interface IWordTokenizer
{
    IEnumerable<string> Tokenize(string text);
}
