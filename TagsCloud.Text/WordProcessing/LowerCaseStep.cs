namespace TagsCloud.Text.WordProcessing;

public class LowerCaseStep : IWordProcessingStep
{
    public IEnumerable<string> Process(IEnumerable<string> words)
    {
        return words.Select(word => word.ToLowerInvariant());
    }
}