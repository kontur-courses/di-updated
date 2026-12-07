using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer.FileReaders;

public class CompositeFileParser : IFileParser
{
    private readonly IReadOnlyList<IFileParser> _readers;

    public CompositeFileParser(IEnumerable<IFileParser> readers)
    {
        _readers = readers.ToList();
    }
    public bool CanParse(FileStream filePath)
    {
        return _readers.Any(r => r.CanParse(filePath));
    }

    public string[] ParseFileWithWords(FileStream filePath)
    {
        var reader = _readers.FirstOrDefault(r => r.CanParse(filePath))
            ?? throw new NotSupportedException($"Нет парсера для {Path.GetExtension(filePath.Name)} файлов");
        return reader.ParseFileWithWords(filePath);
    }
}
