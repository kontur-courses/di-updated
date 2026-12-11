namespace TagsCloudVisualization.TextProcessing;

/// <summary>
/// Исключает слова из заданного списка стоп-слов без учёта регистра.
/// </summary>
public sealed class StopWordFilter(IEnumerable<string> stopWords) : IWordPreprocessingStep
{
    private readonly HashSet<string> excludedWords = new(
        stopWords.Select(word => word.Trim()),
        StringComparer.OrdinalIgnoreCase);

    /// <inheritdoc />
    public IEnumerable<string> Apply(IEnumerable<string> words) =>
        words.Where(word => !excludedWords.Contains(word));
}
