using SkiaSharp;
using System.Drawing;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.Render.Interfaces;

namespace TagsCloudVisualization.Render;

public class SkiaRender : IRenderer
{
    public void Render(
        IReadOnlyList<PlacedWord> words,
        IColorScheme colors,
        Size imageSize,
        SKColor backgroundColor,
        string fontFamily,
        IImageFormat format,
        string outputPath)
    {
        using var bitmap = new SKBitmap(imageSize.Width, imageSize.Height);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(backgroundColor);

        for (var i = 0; i < words.Count; i++)
        {
            var word = words[i];
            var color = colors.Next(i, words.Count);

            using var typeface = SKTypeface.FromFamilyName(fontFamily);
            using var font = new SKFont(typeface, word.FontSize)
            {
                Edging = SKFontEdging.Antialias,
            };
            using var paint = new SKPaint
            {
                Color = color,
                IsAntialias = true,
            };

            var baselineY = word.Rectangle.Top - font.Metrics.Ascent;

            canvas.DrawText(word.Text,
                word.Rectangle.Left,
                baselineY,
                SKTextAlign.Left,
                font,
                paint);
        }

        using var stream = File.Create(outputPath);
        format.Save(bitmap, stream);
    }
}