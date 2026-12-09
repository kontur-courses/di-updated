namespace TagsCloudVisualization.TextProcessing;

public sealed class StopWordFilter(IEnumerable<string> stopWords) : IWordPreprocessingStep
{
    private readonly HashSet<string> excludedWords = new(
        stopWords.Select(word => word.Trim()),
        StringComparer.OrdinalIgnoreCase);

    public IEnumerable<string> Apply(IEnumerable<string> words) =>
        words.Where(word => !excludedWords.Contains(word));
}
