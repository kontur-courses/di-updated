namespace TagsCloudVisualization.TextProcessing;

/// <summary>
/// Убирает пробелы по краям, приводит слова к нижнему регистру и пропускает пустые строки.
/// </summary>
public sealed class WordNormalizer : IWordPreprocessingStep
{
    /// <inheritdoc />
    public IEnumerable<string> Apply(IEnumerable<string> words) =>
        words.Select(word => word.Trim().ToLowerInvariant())
            .Where(word => word.Length > 0);
}
