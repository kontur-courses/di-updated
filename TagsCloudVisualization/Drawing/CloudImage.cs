using System.Drawing;
using SkiaSharp;
using TagsCloudVisualization.Configuration;
using TagsCloudVisualization.Interfaces;

namespace TagsCloudVisualization.Drawing;

/// <summary>
/// Рисует облако по готовому списку частот
/// </summary>
public sealed class CloudImage(IWordColor palette)
{
    /// <summary>
    /// Сначала измеряем и размещаем все слова, чтобы при масштабировании ни одно из них не обрезалось
    /// </summary>
    public SKBitmap Draw((string Word, int Count)[] words, ImageConfig image, ICloudLayouter layouter)
    {
        if (image.Width <= 0 || image.Height <= 0 || image.Gap < 0 || image.Colors.Length == 0)
        {
            throw new InvalidDataException("Проверьте размеры картинки, отступ и список цветов.");
        }

        using var typeface = SKTypeface.FromFamilyName(image.Font);
        using var font = new SKFont(typeface) { Subpixel = true, Hinting = SKFontHinting.None };
        using var paint = new SKPaint { IsAntialias = true };
        var positions = new List<(string Word, float Size, float X, float Y)>();
        var bounds = Rectangle.Empty;
        foreach (var (word, count) in words)
        {
            font.Size = GetFontSize(count);
            font.MeasureText(word, out var text);
            var size = new Size((int)Math.Ceiling(text.Width) + image.Gap + 2,
                (int)Math.Ceiling(text.Height) + image.Gap + 2);
            var rectangle = layouter.PutNextRectangle(size);
            bounds = Rectangle.Union(bounds, rectangle);

            // Skia рисует от базовой линии, а раскладчик возвращает левый верхний угол
            var padding = image.Gap / 2f + 1;
            positions.Add((word, font.Size, rectangle.Left - text.Left + padding, rectangle.Top - text.Top + padding));
        }

        var bitmap = new SKBitmap(image.Width, image.Height);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColor.Parse(image.Background));
        if (positions.Count == 0)
        {
            return bitmap;
        }

        var scale = Math.Min((float)image.Width / bounds.Width, (float)image.Height / bounds.Height);
        canvas.Translate(image.Width / 2f, image.Height / 2f);
        canvas.Scale(scale);
        canvas.Translate(-bounds.Left - bounds.Width / 2f, -bounds.Top - bounds.Height / 2f);
        for (var i = 0; i < positions.Count; i++)
        {
            var position = positions[i];
            font.Size = position.Size;
            paint.Color = palette.GetColor(i, image);
            canvas.DrawText(position.Word, position.X, position.Y, SKTextAlign.Left, font, paint);
        }

        return bitmap;
    }

    /// <summary>
    /// Берём логарифм, чтобы одно очень частое слово не заняло всю картинку
    /// </summary>
    public static float GetFontSize(int count)
    {
        return 24 + 16 * MathF.Log2(count);
    }
}