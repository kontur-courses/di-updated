namespace TagCloud.Abstractions;

public interface IStopWordsProvider
{
    IEnumerable<string> GetStopWords();
}
