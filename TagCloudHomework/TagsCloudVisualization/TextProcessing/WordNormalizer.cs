namespace TagsCloudVisualization.TextProcessing;

public sealed class WordNormalizer : IWordPreprocessingStep
{
    public IEnumerable<string> Apply(IEnumerable<string> words) =>
        words.Select(word => word.Trim().ToLowerInvariant())
            .Where(word => word.Length > 0);
}
