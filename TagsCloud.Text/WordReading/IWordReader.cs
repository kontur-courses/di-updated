namespace TagsCloud.Text.WordReading;

public interface IWordReader
{
    IEnumerable<string> Read(string filePath);
}