namespace TagCloud;

public interface ITextHandler
{
    public IDictionary<string, int> GetWordsFrequencyFromFile(string fileName);
}