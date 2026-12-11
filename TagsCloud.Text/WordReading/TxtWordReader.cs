namespace TagsCloud.Text.WordReading;

public class TxtWordReader : IWordReader
{
    public IEnumerable<string> Read(string filePath) =>
        File.ReadLines(filePath).SelectMany(WordSplitter.SplitIntoWords);
}