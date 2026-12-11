namespace TagsCloudContainer.Core.TextReading;

public interface ITextReader
{
    bool CanRead(string filePath);

    IEnumerable<string> ReadWords(string filePath);
}
