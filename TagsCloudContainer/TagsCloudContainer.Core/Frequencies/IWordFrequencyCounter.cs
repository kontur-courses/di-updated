namespace TagsCloudContainer.Core.Frequencies;

public interface IWordFrequencyCounter
{
    IReadOnlyList<WordFrequency> Count(IEnumerable<string> words);
}
