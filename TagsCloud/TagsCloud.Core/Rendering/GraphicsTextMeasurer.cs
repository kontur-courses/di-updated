using System.Drawing;
using System.Drawing.Text;
using TagsCloud.Core.Layout;

namespace TagsCloud.Core.Rendering;

public class GraphicsTextMeasurer : ITextMeasurer
{
    public Size Measure(string text, string fontFamily, float fontSize)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentException.ThrowIfNullOrWhiteSpace(fontFamily);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fontSize);

        using var bitmap = new Bitmap(1, 1);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        using var font = new Font(fontFamily, fontSize, GraphicsUnit.Pixel);
        var measured = graphics.MeasureString(text, font, PointF.Empty, StringFormat.GenericTypographic);

        return new Size(
            Math.Max(1, (int)Math.Ceiling(measured.Width)),
            Math.Max(1, (int)Math.Ceiling(measured.Height)));
    }
}
