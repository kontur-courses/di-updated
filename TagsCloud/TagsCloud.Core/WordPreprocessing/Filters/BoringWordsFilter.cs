using TagsCloud.Core.Models;
using TagsCloud.Core.WordPreprocessing;

namespace TagsCloud.Core.WordPreprocessing.Filters;

public class BoringWordsFilter(IEnumerable<IBoringWordsProvider> providers) : IWordFilter
{
    private readonly IReadOnlyList<IBoringWordsProvider> providers = [.. providers];

    public IEnumerable<WordToken> Filter(IEnumerable<WordToken> tokens, TextAnalysisSettings settings)
    {
        var boringWords = CreateBoringWords(settings);
        return tokens.Where(token => !boringWords.Contains(token.Value));
    }

    private HashSet<string> CreateBoringWords(TextAnalysisSettings settings)
    {
        var boringWords = new HashSet<string>(
            NormalizeWords(providers.SelectMany(provider => provider.GetWords(settings) ?? [])),
            StringComparer.OrdinalIgnoreCase);

        boringWords.UnionWith(NormalizeWords(settings.AdditionalBoringWords));
        boringWords.ExceptWith(NormalizeWords(settings.ExcludedBoringWords));

        return boringWords;
    }

    private static IEnumerable<string> NormalizeWords(IEnumerable<string> words) =>
        words.Where(word => !string.IsNullOrWhiteSpace(word))
            .Select(word => word.Trim());
}
