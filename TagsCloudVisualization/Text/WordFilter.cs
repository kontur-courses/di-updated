using TagsCloudVisualization.Configuration;

namespace TagsCloudVisualization.Text;

/// <summary>
/// Убирает пустые строки и скучные слова
/// </summary>
public sealed class WordFilter : IWordProcessor
{
    /// <summary>
    /// Приводит слова к нижнему регистру, чтобы «Облако» и «облако» считались одним словом
    /// </summary>
    public IEnumerable<string> Process(IEnumerable<string> words, CloudConfig config)
    {
        var excluded = config.BoringWords.Select(word => word.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return words.Select(word => word.Trim().ToLowerInvariant())
            .Where(word => word.Length > 0 && !excluded.Contains(word));
    }
}