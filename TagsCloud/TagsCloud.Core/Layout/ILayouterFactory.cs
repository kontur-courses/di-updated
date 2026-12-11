using TagsCloud.Core.Models;

namespace TagsCloud.Core.Layout;

public interface ILayouterFactory
{
    string AlgorithmName { get; }
    ICloudLayouter Create(CloudGenerationSettings settings);
}
