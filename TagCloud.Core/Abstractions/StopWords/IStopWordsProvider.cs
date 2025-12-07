namespace TagCloud.Abstractions;

public interface IStopWordsProvider
{
    public IEnumerable<string> ReadWords();
}