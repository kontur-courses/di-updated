using SkiaSharp;
using TagsCloudVisualization.Configuration;

namespace TagsCloudVisualization.Interfaces;

/// <summary>
/// Выбирает цвет для очередного слова
/// </summary>
public interface IWordColor
{
    /// <summary>
    /// Возвращает цвет по номеру слова в раскладке
    /// </summary>
    SKColor GetColor(int index, ImageConfig image);
}