namespace TagsCloud.Text.WordProcessing;

public class WordProcessor(
    IEnumerable<IWordProcessingStep> processingSteps)
{
    public IEnumerable<string> Process(IEnumerable<string> words)
        => processingSteps
            .Aggregate(words,
                (current, step) => step.Process(current));
}