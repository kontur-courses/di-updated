namespace TagsCloudContainer.Core.Tokenization;

public interface ITextTokenizer
{
    IEnumerable<string> Tokenize(string text);
}
