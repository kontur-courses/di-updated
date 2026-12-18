using TagsCloud.Core.Models;

namespace TagsCloud.Core.Layout;

public interface ICloudLayoutBuilder
{
    CloudLayout Build(IReadOnlyList<WeightedWord> words, CloudGenerationSettings settings);
}
