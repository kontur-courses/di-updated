namespace TagsCloudVisualization.TextProcessing;

/// <summary>
/// Применяет шаги предобработки в заданном порядке и подсчитывает частоты слов.
/// </summary>
public sealed class WordProcessor(IEnumerable<IWordPreprocessingStep> steps)
{
    private readonly IWordPreprocessingStep[] preprocessingSteps = steps.ToArray();

    /// <summary>
    /// Возвращает словарь, где ключ - слово после обработок, а значение - число его вхождений.
    /// </summary>
    public IReadOnlyDictionary<string, int> Process(IEnumerable<string> words)
    {
        foreach (var step in preprocessingSteps)
            words = step.Apply(words);

        var frequencies = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var word in words)
            frequencies[word] = frequencies.GetValueOrDefault(word) + 1;

        return frequencies;
    }
}
