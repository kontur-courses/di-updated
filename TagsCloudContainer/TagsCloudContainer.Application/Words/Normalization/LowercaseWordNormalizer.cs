using TagsCloudContainer.Application.Words;

namespace TagsCloudContainer.Application.Words.Normalization;

public sealed class LowercaseWordNormalizer : IWordNormalizer
{
    public string Normalize(string word)
    {
        return word.ToLowerInvariant();
    }
}