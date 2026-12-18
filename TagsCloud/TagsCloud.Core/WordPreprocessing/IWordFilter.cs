using TagsCloud.Core.Models;

namespace TagsCloud.Core.WordPreprocessing;

public interface IWordFilter
{
    IEnumerable<WordToken> Filter(IEnumerable<WordToken> tokens, TextAnalysisSettings settings);
}
