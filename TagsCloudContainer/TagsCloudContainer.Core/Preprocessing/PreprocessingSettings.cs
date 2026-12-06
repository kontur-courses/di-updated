namespace TagsCloudContainer.Core.Preprocessing;

public sealed record PreprocessingSettings
{
    public static PreprocessingSettings Default { get; } = new([]);

    public IReadOnlySet<string> ExcludedWords { get; }

    public PreprocessingSettings(IEnumerable<string> excludedWords)
    {
        ArgumentNullException.ThrowIfNull(excludedWords);

        ExcludedWords = new HashSet<string>(excludedWords, StringComparer.OrdinalIgnoreCase);
    }
}
