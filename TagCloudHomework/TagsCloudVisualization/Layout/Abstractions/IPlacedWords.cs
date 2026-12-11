using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Хранит размещённые слова одного облака и позволяет проверять пересечения.
/// </summary>
public interface IPlacedWords
{
    /// <summary>
    /// Возвращает размещённые слова в порядке добавления.
    /// </summary>
    IReadOnlyList<PlacedWord> Words { get; }

    /// <summary>
    /// Проверяет, пересекается ли кандидат с границами уже размещённых слов.
    /// Касание границ допускается.
    /// </summary>
    bool Intersects(Rectangle candidate);

    /// <summary>
    /// Сохраняет размещённое слово.
    /// </summary>
    void Add(PlacedWord word);
}
