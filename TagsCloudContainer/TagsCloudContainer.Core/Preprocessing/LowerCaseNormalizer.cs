namespace TagsCloudContainer.Core.Preprocessing;

public sealed class LowerCaseNormalizer : IWordNormalizer
{
    public string Normalize(string word)
    {
        ArgumentNullException.ThrowIfNull(word);

        return word.ToLowerInvariant();
    }
}
