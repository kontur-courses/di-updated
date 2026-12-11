namespace TagsCloudContainer.Core.Tokenization;

public class LineTextTokenizer : ITextTokenizer
{
    public IEnumerable<string> Tokenize(string text)
    {
        return text.Split(
            ['\r', '\n'],
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
