namespace TagsCloudContainer.Core.Preprocessing;

public sealed class EmptyWordFilter : IWordFilter
{
    public bool IsAllowed(string word, PreprocessingSettings settings)
    {
        return !string.IsNullOrWhiteSpace(word);
    }
}
