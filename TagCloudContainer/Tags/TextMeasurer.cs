using System.Drawing;

namespace TagCloudContainer;

public class TextMeasurer : ITextMeasurer
{
    public Size Measure(string text, int fontSize)
    {
        using var bitmap = new Bitmap(1, 1);
        using var graphics = Graphics.FromImage(bitmap);
        using var font = new Font(
            FontFamily.GenericSansSerif,
            fontSize,
            FontStyle.Regular,
            GraphicsUnit.Pixel
        );

        var size = graphics.MeasureString(text, font);
        return Size.Ceiling(size);
    }
}