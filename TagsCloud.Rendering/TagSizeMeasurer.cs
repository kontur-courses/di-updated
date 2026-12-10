using SixLabors.Fonts;
using SixLabors.ImageSharp;

namespace TagsCloud.Rendering;

public class TagSizeMeasurer(FontSettings font)
{
    private readonly FontFamily _family = SystemFonts.Get(font.Family);

    public Rectangle Measure(string word, int fontSize)
    {
        var typeface = _family.CreateFont(fontSize);
        var bounds = TextMeasurer.MeasureBounds(word, new TextOptions(typeface));
        return Rectangle.FromLTRB((int)Math.Floor(bounds.Left), (int)Math.Floor(bounds.Top),
            (int)Math.Ceiling(bounds.Right), (int)Math.Ceiling(bounds.Bottom));
    }
}