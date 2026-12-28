namespace TagsCloudVisualization.Interfaces;

/// <summary>
/// Читает слова
/// </summary>
public interface IWordReader
{
    /// <summary>
    /// Возвращает слова в порядке чтения
    /// </summary>
    IEnumerable<string> Read();
}