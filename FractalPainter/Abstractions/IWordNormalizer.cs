namespace FractalPainting.Abstractions;

/// <summary>
/// Осуществляет лемматизацию - приводит слово к начальной форме
/// </summary>
public interface IWordNormalizer
{
    public string Normalize(string word);
}