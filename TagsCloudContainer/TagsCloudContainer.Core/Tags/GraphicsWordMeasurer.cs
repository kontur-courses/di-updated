using System.Drawing;

namespace TagsCloudContainer.Core.Tags;

public sealed class GraphicsWordMeasurer : IWordMeasurer
{
    public Size Measure(string word, string fontFamilyName, float fontSize)
    {
        ArgumentNullException.ThrowIfNull(word);
        ArgumentException.ThrowIfNullOrWhiteSpace(fontFamilyName);

        using var image = new Bitmap(1, 1);
        using var graphics = Graphics.FromImage(image);
        using var fontFamily = new FontFamily(fontFamilyName);
        using var font = new Font(fontFamily, fontSize, GraphicsUnit.Pixel);
        var size = graphics.MeasureString(word, font, PointF.Empty, StringFormat.GenericTypographic);

        return new Size(
            Math.Max(1, (int)Math.Ceiling(size.Width)),
            Math.Max(1, (int)Math.Ceiling(size.Height)));
    }
}
