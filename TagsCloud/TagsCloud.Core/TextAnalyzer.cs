using TagsCloud.Core.Common;
using TagsCloud.Core.Converters;
using TagsCloud.Core.Models;
using TagsCloud.Core.WordExtractors;
using TagsCloud.Core.WordPreprocessing;
using TagsCloud.Core.WordPreprocessing.Filters;

namespace TagsCloud.Core;

public class TextAnalyzer(
    IDocumentLoader documentLoader,
    IEnumerable<IWordExtractor> extractors,
    IEnumerable<IWordNormalizer> normalizers,
    IEnumerable<IWordFilter> filters,
    IWordFrequencyCounter frequencyCounter) : ITextAnalyzer
{
    private readonly StrategyRegistry<IWordExtractor> extractors = TagsCloudRegistries.CreateExtractors(extractors);
    private readonly IReadOnlyList<IWordNormalizer> normalizers =
        [.. normalizers.OrderBy(normalizer => normalizer.Order)];
    private readonly IReadOnlyList<IWordFilter> filters = [.. filters];

    public IReadOnlyList<WordFrequency> Analyze(TextAnalysisSettings settings)
    {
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
}
