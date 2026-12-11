using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.Text.WordProcessing;

public class LemmaStep(IMorphAnalyzer analyzer) : IWordProcessingStep
{
    public IEnumerable<string> Process(IEnumerable<string> words) =>
        words.Select(word => analyzer.Analyze(word).Lemma);
}