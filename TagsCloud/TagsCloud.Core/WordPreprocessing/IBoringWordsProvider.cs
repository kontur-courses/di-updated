using TagsCloud.Core.Models;

namespace TagsCloud.Core.WordPreprocessing;

public interface IBoringWordsProvider
{
    IEnumerable<string> GetWords(TextAnalysisSettings settings);
}
