using SkiaSharp;
using TagsCloudVisualization.Configuration;
using TagsCloudVisualization.Interfaces;

namespace TagsCloudVisualization.Drawing;

/// <summary>
/// Раскрашивает слова в порядке перечисления цветов в конфиге
/// </summary>
public sealed class Palette : IWordColor
{
    /// <summary>
    /// Если цветов меньше, чем слов, начинаем с первого цвета
    /// </summary>
    public SKColor GetColor(int index, ImageConfig image)
    {
        return SKColor.Parse(image.Colors[index % image.Colors.Length]);
    }
}