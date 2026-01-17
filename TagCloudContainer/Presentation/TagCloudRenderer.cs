using System.Drawing;
using System.Drawing.Imaging;

namespace TagCloudContainer;

public class TagCloudRenderer : ICloudVisualizer
{
    public void Render(IEnumerable<Tag> tags, TagCloudSettings settings)
    {
        using var bitmap = new Bitmap(
            settings.ImageWidth,
            settings.ImageHeight
        );

        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(settings.BackgroundColor);

        foreach (var tag in tags)
            DrawTag(graphics, tag);

        bitmap.Save(settings.OutputFilePath, ImageFormat.Png);
    }

    private static void DrawTag(Graphics graphics, Tag tag)
    {
        using var font = new Font(
            FontFamily.GenericSansSerif,
            tag.FontSize,
            FontStyle.Regular,
            GraphicsUnit.Pixel
        );

        using var brush = new SolidBrush(tag.Color);

        graphics.DrawString(
            tag.Word,
            font,
            brush,
            tag.Rectangle.Location
        );
    }
}