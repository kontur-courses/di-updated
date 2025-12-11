namespace TagCloud;

public interface ITextFilter
{
    public IEnumerable<string> GetFilteredText(IEnumerable<string> words);
}