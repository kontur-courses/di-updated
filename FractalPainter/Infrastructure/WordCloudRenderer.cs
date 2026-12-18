using System.Drawing;
using FractalPainting.Abstractions;
using FractalPainting.Domain;

namespace FractalPainting.Infrastructure;

/// <summary>
/// Создает Bitmap облака слов
/// </summary>
public class WordCloudRenderer(ICloudLayouterFactory layouterFactory)
{
    public Bitmap CreateTagCloudBitmap(
        List<SizedWord> wordsWithSizes,
        WordCloudDrawingConfig config)
    {
        var center = new Point(
            config.ImageSize.Width / 2,
            config.ImageSize.Height / 2);
        var layouter = layouterFactory.Create(CloudLayouterType.Circular, center);
        var bitmap = new Bitmap(
            config.ImageSize.Width,
            config.ImageSize.Height);

        using var graphics = Graphics.FromImage(bitmap);
        using var brush = new SolidBrush(config.RectangleColor);

        graphics.Clear(config.BackgroundColor);
        graphics.TextRenderingHint =
            System.Drawing.Text.TextRenderingHint.AntiAlias;

        foreach (var (word, sizePt) in wordsWithSizes)
        {
            using var font = new Font(
                config.FontFamily, sizePt, FontStyle.Bold);

            var textSize = graphics.MeasureString(word, font);

            var rectangleSize = new Size(
                (int)Math.Ceiling(textSize.Width) + config.Spacing,
                (int)Math.Ceiling(textSize.Height) + config.Spacing);

            var rectangle = layouter.PutNextRectangle(rectangleSize);

            graphics.DrawString(
                word,
                font,
                brush,
                rectangle.X + config.Spacing / 2f,
                rectangle.Y + config.Spacing / 2f);
        }

        return bitmap;
    }
}