namespace TagsCloudVisualization.TextProcessing.Sources;

/// <summary>
/// Читает текстовый файл со словами по одному на строку.
/// </summary>
public sealed class TextFileWordSource : IWordSource
{
    /// <inheritdoc />
    public IEnumerable<string> ReadWords(string path) => File.ReadLines(path);
}
