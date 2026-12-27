namespace TagsCloudVisualization.Text;

/// <summary>
/// Читает слова из исходного файла
/// </summary>
public interface IWordReader
{
    /// <summary>
    /// Возвращает слова в порядке появления в тексте
    /// </summary>
    IEnumerable<string> Read(string path);
}