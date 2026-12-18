using TagsCloud.Core.Models;

namespace TagsCloud.Core;

public interface ITextAnalyzer
{
    IReadOnlyList<WordFrequency> Analyze(TextAnalysisSettings settings);
}
