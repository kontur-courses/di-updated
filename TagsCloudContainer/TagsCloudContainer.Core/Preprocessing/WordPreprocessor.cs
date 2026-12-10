using TagsCloudContainer.Core.Preprocessing.Filters;
using TagsCloudContainer.Core.Preprocessing.Transformers;

namespace TagsCloudContainer.Core.Preprocessing;

public class WordPreprocessor : IWordPreprocessor
{
    private readonly IReadOnlyList<IWordTransformer> transformers;
    private readonly IReadOnlyList<IWordFilter> filters;

    public WordPreprocessor(
        IEnumerable<IWordTransformer> transformers,
        IEnumerable<IWordFilter> filters)
    {
        this.transformers = transformers.ToArray();
        this.filters = filters.ToArray();
    }

    public IEnumerable<string> Process(IEnumerable<string> words)
    {
        return words
            .Select(ApplyTransformers)
            .Where(word => !string.IsNullOrWhiteSpace(word))
            .Where(PassesAllFilters);
    }

    private string ApplyTransformers(string word)
    {
        return transformers.Aggregate(word, (current, transformer) => transformer.Transform(current));
    }

    private bool PassesAllFilters(string word)
    {
        return filters.All(filter => filter.ShouldInclude(word));
    }
}
