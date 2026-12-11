using TagsCloud.Core.Models;

namespace TagsCloud.Core.WordPreprocessing;

public class PartOfSpeechFilter : IWordFilter
{
    public IEnumerable<WordToken> Filter(IEnumerable<WordToken> tokens, TextAnalysisSettings settings)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        ArgumentNullException.ThrowIfNull(settings);

        return tokens.Where(token => IsAllowed(token, settings.AllowedPartsOfSpeech));
    }

    private static bool IsAllowed(WordToken token, IReadOnlySet<PartOfSpeech>? allowedPartsOfSpeech)
    {
        ArgumentNullException.ThrowIfNull(token);
        return allowedPartsOfSpeech is null || allowedPartsOfSpeech.Contains(token.PartOfSpeech);
    }
}
