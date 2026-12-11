namespace TagsCloudContainer.Core.Preprocessing;

public sealed record PreprocessingSettings
{
    public static PreprocessingSettings Default { get; } = new([], DefaultMaxWordsCount);

    public IReadOnlySet<string> ExcludedWords { get; }
    public int MaxWordsCount { get; }

    private const int DefaultMaxWordsCount = 100;

    public PreprocessingSettings(IEnumerable<string> excludedWords, int maxWordsCount)
    {
        ArgumentNullException.ThrowIfNull(excludedWords);
        if (maxWordsCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxWordsCount), maxWordsCount,
                "Max words count must be positive");

        ExcludedWords = new HashSet<string>(excludedWords, StringComparer.OrdinalIgnoreCase);
        MaxWordsCount = maxWordsCount;
    }
}
