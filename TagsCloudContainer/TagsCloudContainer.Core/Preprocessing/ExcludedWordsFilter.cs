namespace TagsCloudContainer.Core.Preprocessing;

public sealed class ExcludedWordsFilter : IWordFilter
{
    public bool IsAllowed(string word, PreprocessingSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return !settings.ExcludedWords.Contains(word);
    }
}
