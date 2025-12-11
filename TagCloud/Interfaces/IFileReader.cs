namespace TagCloud;

public interface IFileReader
{
    public IEnumerable<string> TryReadFile(string filePath);
}