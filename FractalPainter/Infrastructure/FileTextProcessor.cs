using FractalPainting.Abstractions;

namespace FractalPainting.Infrastructure;

/// <summary>
/// Класс для предобработки строк файла
/// </summary>
public class FileTextProcessor
{
    private readonly List<IWordTransformer> transformers = [];
    private readonly List<IWordFilter> filters = [];
    
    public string[] Process(string[] lines)
    {
        var result = new List<string>();
        foreach (var line in lines)
        {
            if (!filters.All(filter => filter.IsAllowed(line)))
                continue;
            var transformed = line;
            foreach (var transformer in transformers)
                transformed = transformer.Transform(transformed);
            result.Add(transformed);
        }

        return result.ToArray();
    }

    public FileTextProcessor AddTransformer(IWordTransformer transformer)
    {
        transformers.Add(transformer);
        return this;
    }

    public FileTextProcessor AddFilter(IWordFilter filter)
    {
        filters.Add(filter);
        return this;
    }
}