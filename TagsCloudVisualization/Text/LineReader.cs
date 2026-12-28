using TagsCloudVisualization.Interfaces;

namespace TagsCloudVisualization.Text;

/// <summary>
/// Читает список слов из обычного текстового файла
/// </summary>
/// <param name="path">Путь к файлу со словами</param>
public sealed class LineReader(string path) : IWordReader
{
    /// <summary>
    /// Каждую строку считаем отдельным словом
    /// </summary>
    public IEnumerable<string> Read()
    {
        return File.ReadLines(path);
    }
}