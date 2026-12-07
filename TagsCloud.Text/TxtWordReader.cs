namespace TagsCloud.Text;

public class TxtWordReader : IWordReader
{
    public IEnumerable<string> ReadWords(string filePath) =>
        File.ReadLines(filePath).SelectMany(WordSplitter.SplitIntoWords);
}