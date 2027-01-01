using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using TagsCloud.Core.Common;
using TagsCloud.Core.Models;
using TagsCloud.Core.Rendering.Colorers;

namespace TagsCloud.Core.Rendering;

public class BitmapCloudRenderer(IEnumerable<IWordColorer> colorers) : IBitmapCloudRenderer
{
    private readonly StrategyRegistry<IWordColorer> colorers = TagsCloudRegistries.CreateColorers(colorers);

    public Bitmap Render(CloudLayout layout, CloudGenerationSettings settings)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(settings.ImageSize.Width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(settings.ImageSize.Height);

        var colorer = colorers.Resolve(settings.ColoringStrategy);

        var bitmap = new Bitmap(settings.ImageSize.Width, settings.ImageSize.Height);
        try
        {
            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(settings.BackgroundColor);

            if (layout.Words.Count == 0)
                return bitmap;

            ConfigureGraphics(graphics);
            ApplyCenterAndFitTransform(graphics, layout.BoundingBox, settings.ImageSize);

            using var format = new StringFormat(StringFormat.GenericTypographic)
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap
            };

            var colors = colorer.GetColors(layout, settings);
            if (colors.Count != layout.Words.Count)
            {
                throw new InvalidOperationException(
                    $"Coloring strategy '{colorer.Name}' returned {colors.Count} colors for {layout.Words.Count} words.");
            }

            for (var i = 0; i < layout.Words.Count; i++)
            {
                var word = layout.Words[i];
                using var brush = new SolidBrush(colors[i]);
                using var font = new Font(settings.FontFamily, word.FontSize, GraphicsUnit.Pixel);
                graphics.DrawString(word.Word, font, brush, word.Bounds, format);
            }

            return bitmap;
        }
        catch
        {
            bitmap.Dispose();
            throw;
        }
    }

    private static void ConfigureGraphics(Graphics graphics)
    {
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
    }

    private static void ApplyCenterAndFitTransform(Graphics graphics, Rectangle boundingBox, Size imageSize)
    {
        var scale = Math.Min(
            1f,
            Math.Min(
                (float)imageSize.Width / Math.Max(1, boundingBox.Width),
                (float)imageSize.Height / Math.Max(1, boundingBox.Height)));

        graphics.TranslateTransform(imageSize.Width / 2f, imageSize.Height / 2f);
        graphics.ScaleTransform(scale, scale);
        graphics.TranslateTransform(
            -(boundingBox.Left + boundingBox.Width / 2f),
            -(boundingBox.Top + boundingBox.Height / 2f));
    }
}
