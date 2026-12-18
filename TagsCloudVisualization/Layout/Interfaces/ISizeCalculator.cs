using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Layout.Interfaces;
public interface ISizeCalculator
{
    IReadOnlyList<WordWithSize> Calculate(
        IReadOnlyList<WordFrequency> words,
        string fontFamily,
        int minFontSize,
        int maxFontSize);
}