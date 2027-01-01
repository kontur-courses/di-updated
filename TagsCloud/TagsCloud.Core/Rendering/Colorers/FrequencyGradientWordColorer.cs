using System.Drawing;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering.Colorers;

public class FrequencyGradientWordColorer : GradientWordColorer
{
    public const string StrategyName = "frequency";

    public override string Name => StrategyName;

    protected override IReadOnlyList<Color> GetColors(
        CloudLayout layout,
        CloudGenerationSettings settings,
        Color secondaryColor)
    {
        var minFrequency = layout.Words[0].Frequency;
        var maxFrequency = layout.Words[0].Frequency;

        foreach (var word in layout.Words)
        {
            if (word.Frequency < minFrequency)
                minFrequency = word.Frequency;
            if (word.Frequency > maxFrequency)
                maxFrequency = word.Frequency;
        }

        var colors = new Color[layout.Words.Count];
        if (minFrequency == maxFrequency)
        {
            Array.Fill(colors, settings.ForegroundColor);
            return colors;
        }

        var range = (double)(maxFrequency - minFrequency);
        for (var i = 0; i < layout.Words.Count; i++)
        {
            var ratio = (layout.Words[i].Frequency - minFrequency) / range;
            colors[i] = ColoringHelpers.Interpolate(secondaryColor, settings.ForegroundColor, ratio);
        }

        return colors;
    }
}
