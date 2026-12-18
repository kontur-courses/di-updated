namespace FractalPainting.Abstractions;

/// <summary>
/// Определяет, является ли слово "скучным" или нет
/// </summary>
public interface IBoringWordProvider
{
    public bool IsBoringWord(string word);
}