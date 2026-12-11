using System.Drawing;

namespace TagsCloud.Core.Layout;

public interface ITextMeasurer
{
    Size Measure(string text, string fontFamily, float fontSize);
}
