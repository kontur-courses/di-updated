namespace TagsCloud.Text.WordProcessing;

public interface IWordProcessingStep
{
    IEnumerable<string> Process(IEnumerable<string> words);
}