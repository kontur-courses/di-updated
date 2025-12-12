namespace TagCloudContainer;

public interface IWordProcessor
{
    IEnumerable<string> Process(IEnumerable<string> words);
}