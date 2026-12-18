using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering;

public class FrequencyGradientWordColorer : GradientWordColorer
{
    public override string Name => "frequency";

    protected override double? CalculateRatio(PlacedWord word, CloudLayout layout)
    {
        var minFrequency = layout.Words.Min(w => w.Frequency);
        var maxFrequency = layout.Words.Max(w => w.Frequency);

        return minFrequency == maxFrequency
            ? null
            : (double)(word.Frequency - minFrequency) / (maxFrequency - minFrequency);
    }
}
