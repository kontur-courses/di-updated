using TagsCloud.Core.Models;

namespace TagsCloud.Core.WordPreprocessing;

public class LowerCaseNormalizer : IWordNormalizer
{
    public int Order => 0;

    public WordToken Normalize(WordToken token)
    {
        ArgumentNullException.ThrowIfNull(token);
        return token with { Value = token.Value.ToLowerInvariant() };
    }
}
