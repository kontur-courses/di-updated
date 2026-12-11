namespace TagsCloudContainer.Core.Frequencies;

public sealed record WordFrequency
{
    public string Word { get; }
    public int Count { get; }

    public WordFrequency(string word, int count)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(word);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        Word = word;
        Count = count;
    }
}
