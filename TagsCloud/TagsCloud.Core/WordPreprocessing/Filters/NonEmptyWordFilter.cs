using TagsCloud.Core.Models;

namespace TagsCloud.Core.WordPreprocessing.Filters;

public class NonEmptyWordFilter : IWordFilter
{
    public IEnumerable<WordToken> Filter(IEnumerable<WordToken> tokens, TextAnalysisSettings settings) =>
        tokens.Where(token => !string.IsNullOrWhiteSpace(token.Value));
}
