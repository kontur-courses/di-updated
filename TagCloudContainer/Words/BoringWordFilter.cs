namespace TagCloudContainer;

public class BoringWordFilter : IWordProcessor
{
    private readonly HashSet<string> _boringWords;

    public BoringWordFilter(IEnumerable<string> boringWords)
    {
        _boringWords = new HashSet<string>(boringWords.Select(w => w.ToLowerInvariant()));
    }

    public IEnumerable<string> Process(IEnumerable<string> words)
    {
        var result = new List<string>();
        foreach (var word in words)
        {
            if (!_boringWords.Contains(word.ToLowerInvariant()))
                result.Add(word);
        }
        return result;
    }
}