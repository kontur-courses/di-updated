namespace TagCloudContainer;

public class LowercaseProcessor : IWordProcessor
{
    public IEnumerable<string> Process(IEnumerable<string> words)
    {
        return words.Select(w => w.ToLowerInvariant());
    }
}