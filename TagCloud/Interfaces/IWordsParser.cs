namespace TagCloud;

public interface IWordsParser
{
    IEnumerable<string> ParseText(string text);
}