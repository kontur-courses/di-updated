using TagsCloudVisualization.Configuration;
using TagsCloudVisualization.Interfaces;

namespace TagsCloudVisualization.Text;

/// <summary>
/// Убирает пустые строки и скучные слова
/// </summary>
public sealed class WordFilter : IWordProcessor
{
    /// <summary>
    /// Убирает пробелы по краям и сверяет слова со списком скучных без учёта регистра
    /// </summary>
    public IEnumerable<string> Process(IEnumerable<string> words, CloudConfig config)
    {
        var excluded = config.BoringWords.Select(word => word.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return words.Select(word => word.Trim())
            .Where(word => word.Length > 0 && !excluded.Contains(word));
    }
}