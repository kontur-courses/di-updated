namespace TagsCloudContainer.Core.Frequencies;

public sealed record FrequencyRange
{
    public int Min { get; }
    public int Max { get; }

    public FrequencyRange(int min, int max)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(min);
        ArgumentOutOfRangeException.ThrowIfLessThan(max, min);

        Min = min;
        Max = max;
    }
}
