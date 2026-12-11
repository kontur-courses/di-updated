namespace FractalPainting.Abstractions;

public interface IWordFilter
{
    public bool IsAllowed(string word);
}