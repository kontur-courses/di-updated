namespace FractalPainting.Abstractions;

/// <summary>
/// Задает фильтрацию по частям речи
/// </summary>
public interface IPartOfSpeechFilter
{
    public bool IsAllowed(string word);
}