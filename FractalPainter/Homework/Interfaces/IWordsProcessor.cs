namespace FractalPainting.Homework.Interfaces;

public interface IWordsProcessor
{
    public HashSet<string> ExcludedWords { get; }
    IEnumerable<string> PrepareWords(IEnumerable<string> words);
}