using SixLabors.Fonts;
using SixLabors.ImageSharp;

namespace TagsCloud.Rendering;

public class TagSizeMeasurer(FontSettings font)
{
    private readonly FontFamily _family = SystemFonts.Get(font.Family);

    public Size Measure(string word, int fontSize)
    {
        var typeface = _family.CreateFont(fontSize);
        var bounds = TextMeasurer.MeasureBounds(word, new TextOptions(typeface));

        return new Size(
            (int)Math.Ceiling(bounds.Width),
            (int)Math.Ceiling(bounds.Height));
    }
}