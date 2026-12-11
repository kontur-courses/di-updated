using SixLabors.ImageSharp;
using WordCloudGenerator.Rendering;
using WordCloudGenerator.Words;

namespace WordCloudGenerator.Layout.Interfaces
{
    public interface IWordSizeCalculator
    {
        SizeF Calculate(Word word, int maxFrequency, FontSettings font);
    }
}