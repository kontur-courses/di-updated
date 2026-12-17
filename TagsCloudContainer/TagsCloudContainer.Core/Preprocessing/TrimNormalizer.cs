namespace TagsCloudContainer.Core.Preprocessing;

public sealed class TrimNormalizer : IWordNormalizer
{
    public string Normalize(string word)
    {
        ArgumentNullException.ThrowIfNull(word);

        return word.Trim();
    }
}
