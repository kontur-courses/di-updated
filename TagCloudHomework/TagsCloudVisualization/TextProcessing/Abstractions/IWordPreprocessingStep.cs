namespace TagsCloudVisualization.TextProcessing;

public interface IWordPreprocessingStep
{
    IEnumerable<string> Apply(IEnumerable<string> words);
}
