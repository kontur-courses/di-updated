using Nestor;
using TagsCloudContainer.TagCloudService.Abstractions;

namespace TagsCloudContainer.TagCloudService;

public class WordFrequencyCounter : IWordFrequencyCounter
{
    private readonly NestorMorph _nestor;

    public WordFrequencyCounter(NestorMorph nestor)
    {
        _nestor = nestor;
    }
    public Dictionary<string, int> CountWordFrequencies(string[] words)
    {
        if (words == null)
            return [];

        return words
            .Where(w => !string.IsNullOrWhiteSpace(w) && !IsWordBoring(w))
            .GroupBy(w => w)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    private bool IsWordBoring(string word)
    {
        var wordVariants = _nestor.WordInfo(word);
        return wordVariants.Any(variant => variant.Tag.Pos == Pos.Preposition || variant.Tag.Pos == Pos.Pronoun || variant.Tag.Pos == Pos.Conjunction);
    } 
}
