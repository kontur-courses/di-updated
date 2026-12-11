using TagsCloud.Core.Common;
using TagsCloud.Core.Converters;
using TagsCloud.Core.Models;
using TagsCloud.Core.WordExtractors;
using TagsCloud.Core.WordPreprocessing;

namespace TagsCloud.Core;

public class TextAnalyzer(
    IDocumentLoader documentLoader,
    IEnumerable<IWordExtractor> extractors,
    IEnumerable<IWordNormalizer> normalizers,
    IEnumerable<IWordFilter> filters,
    IWordFrequencyCounter frequencyCounter) : ITextAnalyzer
{
    private readonly IDocumentLoader documentLoader =
        documentLoader ?? throw new ArgumentNullException(nameof(documentLoader));
    private readonly StrategyRegistry<IWordExtractor> extractors = TagsCloudRegistries.CreateExtractors(extractors);
    private readonly IReadOnlyList<IWordNormalizer> normalizers =
        normalizers is not null
            ? [.. normalizers.Select(ValidateNotNull).OrderBy(normalizer => normalizer.Order)]
            : throw new ArgumentNullException(nameof(normalizers));
    private readonly IReadOnlyList<IWordFilter> filters =
        filters is not null
            ? [.. filters.Select(ValidateNotNull)]
            : throw new ArgumentNullException(nameof(filters));
    private readonly IWordFrequencyCounter frequencyCounter =
        frequencyCounter ?? throw new ArgumentNullException(nameof(frequencyCounter));

    public IReadOnlyList<WordFrequency> Analyze(TextAnalysisSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentException.ThrowIfNullOrWhiteSpace(settings.ExtractionMode);

        var extractor = extractors.Resolve(settings.ExtractionMode);
        var document = documentLoader.Load(settings.InputFilePath);

        var tokens = extractor.Extract(document)
            .Select(word => new WordToken(word))
            .Select(NormalizeToken);

        var filteredTokens = filters.Aggregate(tokens, (current, filter) => filter.Filter(current, settings));

        return frequencyCounter.Count(filteredTokens);
    }

    private WordToken NormalizeToken(WordToken token) =>
        normalizers.Aggregate(token, (current, normalizer) => normalizer.Normalize(current));

    private static T ValidateNotNull<T>(T item) where T : class
    {
        ArgumentNullException.ThrowIfNull(item);
        return item;
    }
}
