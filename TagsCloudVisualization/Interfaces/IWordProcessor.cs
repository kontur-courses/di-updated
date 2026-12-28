using TagsCloudVisualization.Configuration;

namespace TagsCloudVisualization.Interfaces;

/// <summary>
/// Один из этапов предобработки текста
/// </summary>
public interface IWordProcessor
{
    /// <summary>
    /// Подготавливает слова к подсчёту частот
    /// </summary>
    IEnumerable<string> Process(IEnumerable<string> words, CloudConfig config);
}