using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.Text.WordProcessing;

public class PartOfSpeechFilter(
    IMorphAnalyzer analyzer,
    IReadOnlySet<PartOfSpeech> allowedPartsOfSpeech)
    : IWordProcessingStep
{
    private readonly Dictionary<string, bool> _cache = new(StringComparer.OrdinalIgnoreCase);

    public IEnumerable<string> Process(IEnumerable<string> words) =>
        words.Where(word =>
        {
            if (!_cache.TryGetValue(word, out var isAllowed))
            {
                isAllowed = IsAllowed(word);
                _cache[word] = isAllowed;
            }

            return isAllowed;
        });

    private bool IsAllowed(string word)
    {
        var wordInfo = analyzer.Analyze(word);

        return allowedPartsOfSpeech.Contains(wordInfo.Class);
    }
}