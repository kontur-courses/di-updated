using FractalPainting.Abstractions;

namespace FractalPainting.Infrastructure.WordFilters;

public class UpdatableBoringWordProvider : IWordFilter
{
    private readonly HashSet<string> _boringWords = [];

    public UpdatableBoringWordProvider(IEnumerable<string> boringWords)
    {
        foreach (var word in boringWords)
            _boringWords.Add(word);
    }

    public UpdatableBoringWordProvider() : this([])
    {
    }

    public void AddBoringWord(string word)
    {
        _boringWords.Add(word);
    }

    public bool IsAllowed(string word)
    {
        return !_boringWords.Contains(word);
    }
}