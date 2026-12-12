using TagsCloudContainer.Application.Words;

namespace TagsCloudContainer.Application.Words.Normalization;

public sealed class TrimWordNormalizer : IWordNormalizer
{
    public string Normalize(string word)
    {
        return word.Trim();
    }
}