namespace TagsCloudContainer.Core.Preprocessing;

public interface IWordPreprocessor
{
    IEnumerable<string> Process(IEnumerable<string> words);
}
