using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Core.Analysis;

public interface ITextAnalyzer
{
    IReadOnlyList<WeightedWord> AnalyzeFile(string filePath);
}
