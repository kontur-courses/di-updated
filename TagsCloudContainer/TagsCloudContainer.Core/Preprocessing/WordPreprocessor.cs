namespace TagsCloudContainer.Core.Preprocessing;

public sealed class WordPreprocessor
{
    private readonly IReadOnlyList<IWordNormalizer> normalizers;
    private readonly IReadOnlyList<IWordFilter> filters;

    public WordPreprocessor(IEnumerable<IWordNormalizer> normalizers, IEnumerable<IWordFilter> filters)
    {
        ArgumentNullException.ThrowIfNull(normalizers);
        ArgumentNullException.ThrowIfNull(filters);

        this.normalizers = normalizers.ToList();
        this.filters = filters.ToList();
    }

    public IEnumerable<string> Preprocess(IEnumerable<string> words, PreprocessingSettings settings)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentNullException.ThrowIfNull(settings);

        return words
            .Select(Normalize)
            .Where(word => IsAllowed(word, settings));
    }

    private string Normalize(string word)
    {
        return normalizers.Aggregate(word, (current, normalizer) => normalizer.Normalize(current));
    }

    private bool IsAllowed(string word, PreprocessingSettings settings)
    {
        return filters.All(filter => filter.IsAllowed(word, settings));
    }
}
