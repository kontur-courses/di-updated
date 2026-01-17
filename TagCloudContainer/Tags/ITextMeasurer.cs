using System.Drawing;

namespace TagCloudContainer;

public interface ITextMeasurer
{
    Size Measure(string text, int fontSize);
}