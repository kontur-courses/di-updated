using System.Drawing;

namespace TagsCloudContainer.Core.Tags;

public interface IWordMeasurer
{
    Size Measure(string word, string fontFamilyName, float fontSize);
}
