namespace TagsCloudContainer.Core.Domain;

public record WeightedWord
{
    public WeightedWord(string value, int frequency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(frequency);

        Value = value;
        Frequency = frequency;
    }

    public string Value { get; }

    public int Frequency { get; }
}
