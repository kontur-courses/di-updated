using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Core.Analysis;

public interface IWordCounter
{
    IReadOnlyList<WeightedWord> Count(IEnumerable<string> words);
}
