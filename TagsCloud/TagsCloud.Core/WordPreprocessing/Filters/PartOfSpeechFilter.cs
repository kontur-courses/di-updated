using TagsCloud.Core.Models;

namespace TagsCloud.Core.WordPreprocessing.Filters;

public class PartOfSpeechFilter : IWordFilter
{
    public IEnumerable<WordToken> Filter(IEnumerable<WordToken> tokens, TextAnalysisSettings settings) =>
        tokens.Where(token =>
            settings.AllowedPartsOfSpeech is null || settings.AllowedPartsOfSpeech.Contains(token.PartOfSpeech));
}
