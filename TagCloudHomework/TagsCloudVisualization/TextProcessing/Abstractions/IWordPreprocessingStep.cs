namespace TagsCloudVisualization.TextProcessing;

/// <summary>
/// Описывает один шаг предобработки слов.
/// </summary>
public interface IWordPreprocessingStep
{
    /// <summary>
    /// Применяет шаг к последовательности слов и возвращает результат.
    /// </summary>
    IEnumerable<string> Apply(IEnumerable<string> words);
}
