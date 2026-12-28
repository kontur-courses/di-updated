namespace TagsCloudVisualization.Configuration;

/// <summary>
/// Настройки одного изображения
/// </summary>
public sealed class ImageConfig
{
    /// <summary>
    /// Имя файла с расширением png, jpg или jpeg
    /// </summary>
    public required string FileName { get; init; }

    /// <summary>
    /// Ширина картинки в пикселях
    /// </summary>
    public int Width { get; init; } = 1000;

    /// <summary>
    /// Высота картинки в пикселях
    /// </summary>
    public int Height { get; init; } = 800;

    /// <summary>
    /// Название шрифта для всех слов
    /// </summary>
    public string Font { get; init; } = "Arial";

    /// <summary>
    /// Цвет фона
    /// </summary>
    public string Background { get; init; } = "#FFFFFF";

    /// <summary>
    /// Цвета слов, перебираются по кругу
    /// </summary>
    public string[] Colors { get; init; } = ["#183153", "#087E8B"];

    /// <summary>
    /// Зазор между словами до масштабирования облака
    /// </summary>
    public int Gap { get; init; } = 4;

    /// <summary>
    /// По какому алгоритму размещать слова
    /// </summary>
    public string Layout { get; init; } = "spiral";
}