namespace TagsCloudVisualization.Text;

/// <summary>
/// Читает список слов из обычного текстового файла
/// </summary>
public sealed class LineReader : IWordReader
{
    /// <summary>
    /// Каждую строку считаем отдельным словом
    /// </summary>
    public IEnumerable<string> Read(string path)
    {
        return File.ReadLines(path);
    }
}