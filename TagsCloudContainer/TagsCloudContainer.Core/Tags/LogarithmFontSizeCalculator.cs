using TagsCloudContainer.Core.Frequencies;

namespace TagsCloudContainer.Core.Tags;

public sealed class LogarithmFontSizeCalculator : IFontSizeCalculator
{
    public const string Name = "logarithm";

    public string ScaleName => Name;

    public float Calculate(int frequency, FrequencyRange range, FontSettings settings)
    {
        ArgumentNullException.ThrowIfNull(range);
        ArgumentNullException.ThrowIfNull(settings);
        if (frequency < range.Min || frequency > range.Max)
            throw new ArgumentOutOfRangeException(nameof(frequency), frequency,
                $"Frequency must be between {range.Min} and {range.Max}");

        if (range.Min == range.Max)
            return settings.MaxSize;

        var ratio = (float)((Math.Log(frequency) - Math.Log(range.Min)) / (Math.Log(range.Max) - Math.Log(range.Min)));
        return settings.MinSize + ratio * (settings.MaxSize - settings.MinSize);
    }
}
