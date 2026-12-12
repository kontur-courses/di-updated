using System.Collections.Generic;

namespace TagsCloudContainer.Application.Words;

public interface IWordFrequencyAnalyzer
{
    IReadOnlyList<WordFrequency> Analyze(IEnumerable<string> words);
}