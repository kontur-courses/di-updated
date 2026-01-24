namespace TagCloudContainer;

public interface IWordFrequencyAnalyzer
{
    Dictionary<string, int> GetFrequencies(IEnumerable<string> words);
}