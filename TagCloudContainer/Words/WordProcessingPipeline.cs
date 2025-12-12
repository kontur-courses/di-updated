namespace TagCloudContainer;

public class WordProcessingPipeline : IWordProcessor
{
    private readonly IWordProcessor[] _processors;

    public WordProcessingPipeline(params IWordProcessor[] processors)
    {
        _processors = processors;
    }

    public IEnumerable<string> Process(IEnumerable<string> words)
    {
        var current = words;
        foreach (var processor in _processors)
            current = processor.Process(current);
        return current;
    }
}