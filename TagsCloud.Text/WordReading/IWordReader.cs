namespace TagsCloud.Text.WordReading;

public interface IWordReader
{
    IEnumerable<string> ReadWords(string filePath);
}