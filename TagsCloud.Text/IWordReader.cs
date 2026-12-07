namespace TagsCloud.Text;

public interface IWordReader
{
    IEnumerable<string> ReadWords(string filePath);
}