using TagsCloudContainer.FileService.Abstractions;

namespace TagsCloudContainer.FileService.FileParsers;

public class CompositeFileParser : IFileParser
{
    private readonly IReadOnlyDictionary<string, IFileParser> _parsersByExtension;
    public IReadOnlySet<string> SupportedFileTypes =>
        _parsersByExtension.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase);

    public CompositeFileParser(IEnumerable<IFileParser> parsers)
    {
        var newParsersByExtension = new Dictionary<string, IFileParser>(StringComparer.OrdinalIgnoreCase);
        foreach (var parser in parsers)
        {
            foreach (var extension in parser.SupportedFileTypes)
            {
                newParsersByExtension[extension] = parser;
            }
        }
        _parsersByExtension = newParsersByExtension;
    }

    public string[] ParseFileWithWords(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Путь к файлу не может быть пустым.");
        }

        var extension = Path.GetExtension(filePath);
        if (!_parsersByExtension.TryGetValue(extension, out var parser))
            throw new NotSupportedException($"Нет парсера для {extension} файлов");

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл не найден: {filePath}");

        return parser.ParseFileWithWords(filePath);
    }
}
