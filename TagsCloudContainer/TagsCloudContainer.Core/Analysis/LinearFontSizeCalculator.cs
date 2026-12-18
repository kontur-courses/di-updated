namespace TagsCloudContainer.Core.Analysis;

public class LinearFontSizeCalculator : IFontSizeCalculator
{
    public float Calculate(int frequency, int minFrequency, int maxFrequency, float minFontSize, float maxFontSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minFrequency);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxFrequency, minFrequency);
        ArgumentOutOfRangeException.ThrowIfLessThan(frequency, minFrequency);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(frequency, maxFrequency);

        if (!float.IsFinite(minFontSize) || minFontSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minFontSize), minFontSize, "Minimum font size must be positive and finite.");
        }

        if (!float.IsFinite(maxFontSize) || maxFontSize < minFontSize)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxFontSize),
                maxFontSize,
                "Maximum font size must be finite and not less than minimum font size.");
        }

        if (maxFrequency == minFrequency)
        {
            return maxFontSize;
        }

        var weight = (float)(frequency - minFrequency) / (maxFrequency - minFrequency);
        return minFontSize + (maxFontSize - minFontSize) * weight;
    }
}
