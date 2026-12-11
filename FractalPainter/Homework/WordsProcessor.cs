using FractalPainting.Homework.Interfaces;

namespace FractalPainting.Homework;
public class WordsProcessor : IWordsProcessor
{
    public HashSet<string> ExcludedWords { get; }

    public WordsProcessor(HashSet<string> excludedWords)
    {
        ExcludedWords = excludedWords;
    }

    public string? PrepareString(string s)
    {
        return ExcludedWords.Contains(s)
            ? null
            : s.ToLower();
    }

    public IEnumerable<string> PrepareWords(IEnumerable<string> words)
    {
        return words
            .Where(s => !ExcludedWords.Contains(s))
            .Select(s => s.ToLower());
    }
}
