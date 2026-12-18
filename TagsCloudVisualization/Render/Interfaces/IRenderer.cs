using SkiaSharp;
using System.Drawing;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.Render.Interfaces;

namespace TagsCloudVisualization.Render;

public interface IRenderer
{
    void Render(
        IReadOnlyList<PlacedWord> words,
        IColorScheme colors,
        Size imageSize,
        SKColor backgroundColor,
        string fontFamily,
        IImageFormat format,
        string outputPath);
}