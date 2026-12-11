using TagsCloud.Core.Models;

namespace TagsCloud.Core.WordPreprocessing;

public class BoringWordsFilter(IEnumerable<IBoringWordsProvider> providers) : IWordFilter
{
    private readonly IReadOnlyList<IBoringWordsProvider> providers =
        providers is not null
            ? [.. providers.Select(ValidateProvider)]
            : throw new ArgumentNullException(nameof(providers));

    public IEnumerable<WordToken> Filter(IEnumerable<WordToken> tokens, TextAnalysisSettings settings)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        ArgumentNullException.ThrowIfNull(settings);

        var boringWords = CreateBoringWords(settings);
        return tokens.Where(token => IsNotBoring(token, boringWords));
    }

    private HashSet<string> CreateBoringWords(TextAnalysisSettings settings)
    {
        var boringWords = new HashSet<string>(
            NormalizeWords(providers.SelectMany(provider => provider.GetWords(settings) ?? [])),
            StringComparer.OrdinalIgnoreCase);

        if (settings.AdditionalBoringWords is not null)
            boringWords.UnionWith(NormalizeWords(settings.AdditionalBoringWords));

        if (settings.ExcludedBoringWords is not null)
            boringWords.ExceptWith(NormalizeWords(settings.ExcludedBoringWords));

        return boringWords;
    }

    private static IEnumerable<string> NormalizeWords(IEnumerable<string> words) =>
        words.Where(word => !string.IsNullOrWhiteSpace(word))
            .Select(word => word.Trim());

    private static bool IsNotBoring(WordToken token, HashSet<string> boringWords)
    {
        ArgumentNullException.ThrowIfNull(token);
        return !boringWords.Contains(token.Value);
    }

    private static IBoringWordsProvider ValidateProvider(IBoringWordsProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        return provider;
    }
}
