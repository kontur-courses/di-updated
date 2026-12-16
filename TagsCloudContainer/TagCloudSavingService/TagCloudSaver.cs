using System.Drawing;
using System.Runtime.Versioning;
using TagsCloudContainer.Models;
using TagsCloudContainer.TagCloudSavingService.Abstractions;

namespace TagsCloudContainer.TagCloudSavingService;

public class TagCloudSaver : ITagCloudSaver
{
    private static readonly StringFormat TypographicFormat = (StringFormat)StringFormat.GenericTypographic.Clone();

    [SupportedOSPlatform("windows")]
    public void Save(RectangledWord[] tagCloud, TagCloudSaverSettings settings)
    {
        var outputFilePath = Path.Combine(settings.OutputFilePath, settings.OutputFileName + "." + settings.ImageFormat.ToString().ToLower());
        var outputDirectory = Path.GetDirectoryName(Path.GetFullPath(outputFilePath));
        Directory.CreateDirectory(outputDirectory!);

        using var bitmap = Render(tagCloud, settings);
        bitmap.Save(outputFilePath, settings.ImageFormat);
    }

    [SupportedOSPlatform("windows")]
    public Bitmap Render(RectangledWord[] tagCloud, TagCloudSaverSettings settings)
    {
        var bitmap = new Bitmap(settings.ImageWidth, settings.ImageHeight);
        using var graphics = Graphics.FromImage(bitmap);
        using var textBrush = new SolidBrush(settings.TextColor);
        graphics.Clear(settings.BackgroundColor);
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
            using var font = new Font(settings.FontFamily, tag.FontSize, GraphicsUnit.Pixel);
            graphics.DrawString(tag.Word, font, textBrush, tag.Rectangle, TypographicFormat);
        }

        return bitmap;
    }
}
