using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.Text.WordProcessing;

public class PartOfSpeechFilter(
    IMorphAnalyzer analyzer,
    IReadOnlySet<PartOfSpeech> allowedPartsOfSpeech)
    : IWordProcessingStep
{
    public IEnumerable<string> Process(IEnumerable<string> words) =>
        words.Where(IsAllowed);

    private bool IsAllowed(string word)
    {
        var wordInfo = analyzer.Analyze(word);

        return allowedPartsOfSpeech.Contains(wordInfo.Class);
    }
}