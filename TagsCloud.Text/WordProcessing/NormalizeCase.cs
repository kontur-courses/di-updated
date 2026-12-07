namespace TagsCloud.Text.WordProcessing;

public class NormalizeCase(bool toLower = true) : IWordProcessingStep
{
    public IEnumerable<string> Process(IEnumerable<string> words)
    {
        return words.Select(word => toLower
            ? word.ToLowerInvariant()
            : word.ToUpperInvariant());
    }
}