using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Последовательно размещает слова в облаке.
/// </summary>
public interface ICloudLayouter
{
    /// <summary>
    /// Возвращает слова в порядке размещения.
    /// </summary>
    IReadOnlyList<PlacedWord> PlacedWords { get; }

    /// <summary>
    /// Размещает слово по размерам и возвращает его с найденными границами.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Измеренная ширина или высота меньше либо равна нулю.</exception>
    PlacedWord PutNextWord(string text, float fontSize, Size measuredSize);
}
