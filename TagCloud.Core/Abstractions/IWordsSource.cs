namespace TagCloud.Abstractions;

public interface IWordsSource
{
    IEnumerable<string> ReadWords();
}
