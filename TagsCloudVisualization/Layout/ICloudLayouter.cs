using System.Drawing;

namespace TagsCloudVisualization.Layout;

/// <summary>
/// Размещает слова с учётом уже занятых мест
/// </summary>
public interface ICloudLayouter
{
    /// <summary>
    /// Находит место для очередного слова
    /// </summary>
    Rectangle PutNextRectangle(Size rectangleSize);
}