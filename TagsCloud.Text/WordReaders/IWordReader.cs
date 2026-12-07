namespace TagsCloud.Text.WordReaders;

public interface IWordReader
{
    IEnumerable<string> ReadWords(string filePath);
}