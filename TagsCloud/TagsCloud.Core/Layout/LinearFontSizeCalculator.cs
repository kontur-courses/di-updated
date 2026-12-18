using TagsCloud.Core.Models;

namespace TagsCloud.Core.Layout;

public class LinearFontSizeCalculator : IFontSizeCalculator
{
    public IReadOnlyList<WeightedWord> Calculate(
        IReadOnlyList<WordFrequency> words,
        float minFontSize,
        float maxFontSize)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minFontSize);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxFontSize, minFontSize);

        if (words.Count == 0)
            return [];

        var minCount = words.Min(w => w.Count);
        var maxCount = words.Max(w => w.Count);

        if (minCount == maxCount)
        {
            var uniformSize = (minFontSize + maxFontSize) / 2f;
            return words
                .Select(w => new WeightedWord(w.Word, w.Count, uniformSize))
                .ToList();
        }

        var countRange = (float)(maxCount - minCount);
        var fontRange = maxFontSize - minFontSize;

        return words
            .Select(w =>
            {
                var ratio = (w.Count - minCount) / countRange;
                var fontSize = minFontSize + ratio * fontRange;
                return new WeightedWord(w.Word, w.Count, fontSize);
            })
            .ToList();
    }
}
