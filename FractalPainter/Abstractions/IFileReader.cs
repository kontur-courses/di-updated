namespace FractalPainting.Abstractions;

/// <summary>
/// Интерфейс для классов чтения текста из файлов разных форматов
/// </summary>
public interface IFileReader
{
    public string[] ReadLines(string path);
}