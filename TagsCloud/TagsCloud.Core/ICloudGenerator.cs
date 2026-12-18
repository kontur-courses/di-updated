using TagsCloud.Core.Models;

namespace TagsCloud.Core;

public interface ICloudGenerator
{
    byte[] Generate(IReadOnlyList<WordFrequency> words, CloudGenerationSettings settings);
}
