using TagsCloud.Core.Models;

namespace TagsCloud.Core.WordPreprocessing;

public interface IWordNormalizer
{
    int Order => 0;
    WordToken Normalize(WordToken token);
}
