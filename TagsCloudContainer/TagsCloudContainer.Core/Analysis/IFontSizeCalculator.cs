namespace TagsCloudContainer.Core.Analysis;

public interface IFontSizeCalculator
{
    float Calculate(int frequency, int minFrequency, int maxFrequency, float minFontSize, float maxFontSize);
}
