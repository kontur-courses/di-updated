namespace TagsCloud.Text.WordProcessing;

public record WordFrequency(string Word, int Frequency);

public class WordFrequencyCounter
{
    public IReadOnlyList<WordFrequency> Count(IEnumerable<string> words)
        => words.GroupBy(word => word)
            .Select(group => new WordFrequency(group.Key, group.Count()))
            .OrderByDescending(wordFrequency => wordFrequency.Frequency)
            .ThenBy(wordFrequency => wordFrequency.Word, StringComparer.Ordinal)
            .ToList();
}