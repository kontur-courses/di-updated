using TagsCloud.Core.Models;

namespace TagsCloud.Core.WordPreprocessing;

public class NonEmptyWordFilter : IWordFilter
{
    public IEnumerable<WordToken> Filter(IEnumerable<WordToken> tokens, TextAnalysisSettings settings)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        ArgumentNullException.ThrowIfNull(settings);

        return tokens.Where(IsNonEmpty);
    }

    private static bool IsNonEmpty(WordToken token)
    {
        ArgumentNullException.ThrowIfNull(token);
        return !string.IsNullOrWhiteSpace(token.Value);
    }
}
