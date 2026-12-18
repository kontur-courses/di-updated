namespace TagsCloud.Text.MorphAnalysis;

public class CachedMorphAnalyzer(IMorphAnalyzer morphAnalyzer) : IMorphAnalyzer
{
    private readonly Dictionary<string, WordInfo> _cache = new(StringComparer.OrdinalIgnoreCase);

    public WordInfo Analyze(string word)
    {
        if (!_cache.TryGetValue(word, out var wordInfo))
        {
            wordInfo = morphAnalyzer.Analyze(word);
            _cache[word] = wordInfo;
        }

        return wordInfo;
    }
}