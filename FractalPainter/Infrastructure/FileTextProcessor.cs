using FractalPainting.Abstractions;

namespace FractalPainting.Infrastructure;

/// <summary>
/// Класс для предобработки строк файла
/// </summary>
public class FileTextProcessor(
    IEnumerable<IWordTransformer> transformers,
    IEnumerable<IWordFilter> filters)
{
    public string[] Process(string[] lines)
    {
        return lines
            .Select(TransformWord)
            .Where(word => filters.All(filter => filter.IsAllowed(word)))
            .ToArray();
    }

    private string TransformWord(string word)
    {
        foreach (var transformer in transformers)
            word = transformer.Transform(word);

        return word;
    }
}