namespace TagsCloudContainer.Core.Preprocessing;

public sealed record PreprocessingSettings
{
    public static PreprocessingSettings Default { get; } = new(new HashSet<string>());

    public IReadOnlySet<string> ExcludedWords { get; }

    public PreprocessingSettings(IReadOnlySet<string> excludedWords)
    {
        ArgumentNullException.ThrowIfNull(excludedWords);

        ExcludedWords = excludedWords;
    }
}
