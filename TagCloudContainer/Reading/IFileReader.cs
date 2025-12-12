namespace TagCloudContainer;

public interface IFileReader
{
    IEnumerable<string> ReadAllWords(string source);
}