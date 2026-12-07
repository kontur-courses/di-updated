using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;
using TagsCloudContainer.Abstractions;
using TagsCloudContainer.Models;

namespace TagsCloudContainer;

public class TagCloudSaver : ITagCloudSaver
{
    private static readonly StringFormat TypographicFormat = (StringFormat)StringFormat.GenericTypographic.Clone();

    [SupportedOSPlatform("windows")]
    public void Save(RectangledWord[] tagCloud, string fontFamily, string outputPath, string name, ImageFormat format, int width, int height, Color bgColor, Color textColor)
    {
        using var bitmap = Render(tagCloud, fontFamily, width, height, bgColor, textColor);
        bitmap.Save(Path.Combine(outputPath, name + "." + format.ToString().ToLower()), format);
    }

    [SupportedOSPlatform("windows")]
    public Bitmap Render(RectangledWord[] tagCloud, string fontFamily, int width, int height, Color bgColor, Color textColor)
    {
        var bitmap = new Bitmap(width, height);
        using var graphics = Graphics.FromImage(bitmap);
        using var textBrush = new SolidBrush(textColor);
        graphics.Clear(bgColor);
        foreach (var tag in tagCloud)
        {
            if (tag.Rectangle.Width >= 2 && tag.Rectangle.Height >= 2)
            {
                graphics.DrawRectangle(Pens.Black, tag.Rectangle.X, tag.Rectangle.Y, tag.Rectangle.Width - 1, tag.Rectangle.Height - 1);
            }
            else
            {
                graphics.FillRectangle(Brushes.Black, tag.Rectangle.X, tag.Rectangle.Y, tag.Rectangle.Width, tag.Rectangle.Height);
            }
            using var font = new Font(fontFamily, tag.FontSize, GraphicsUnit.Pixel);
            graphics.DrawString(tag.Word, font, textBrush, tag.Rectangle, TypographicFormat);
        }

        return bitmap;
    }
}
