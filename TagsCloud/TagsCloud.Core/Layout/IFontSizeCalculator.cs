using TagsCloud.Core.Models;

namespace TagsCloud.Core.Layout;

public interface IFontSizeCalculator
{
    IReadOnlyList<WeightedWord> Calculate(
        IReadOnlyList<WordFrequency> words,
        float minFontSize,
        float maxFontSize);
}
