namespace TagsCloud.Text.WordProcessing;

public record WordFrequency(string Word, int Frequency);

public static class WordFrequencyCounter
{
    public static IReadOnlyList<WordFrequency> Count(IEnumerable<string> words)
        => words.GroupBy(word => word)
            .Select(group => new WordFrequency(group.Key, group.Count()))
            .OrderBy(wordFrequency => wordFrequency.Frequency)
            .ThenBy(wordFrequency => wordFrequency.Word, StringComparer.Ordinal)
            .ToList();
}