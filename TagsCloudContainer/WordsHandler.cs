using Nestor;
using Nestor.Models;
using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer;

public class WordsHandler : IWordsHandler
{
    private readonly NestorMorph _nestor;

    public WordsHandler(NestorMorph nestor)
    {
        _nestor = nestor;
    }
    public Dictionary<string, int> HandleWordsToDictionary(string[] words)
    {
        var result = new Dictionary<string, int>();
        if (words == null)
            return result;

        return words
            .Where(w => !string.IsNullOrEmpty(w) && !IsWordBoring(w))
            .GroupBy(w => w)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    private bool IsWordBoring(string word)
    {
        var wordVariants = _nestor.WordInfo(word);
        return wordVariants.Any(variant => variant.Tag.Pos == Pos.Preposition || variant.Tag.Pos == Pos.Pronoun);
    } 
}
