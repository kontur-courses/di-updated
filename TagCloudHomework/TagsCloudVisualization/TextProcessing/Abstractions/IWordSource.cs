namespace TagsCloudVisualization.TextProcessing.Sources;

/// <summary>
/// Предоставляет слова из входного файла.
/// </summary>
public interface IWordSource
{
    /// <summary>
    /// Возвращает последовательность слов из файла по указанному пути.
    /// </summary>
    IEnumerable<string> ReadWords(string path);
}
