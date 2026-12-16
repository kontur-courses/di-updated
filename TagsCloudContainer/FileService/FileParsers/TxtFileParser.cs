using TagsCloudContainer.FileService.Abstractions;

namespace TagsCloudContainer.FileService.FileParsers;

public class TxtFileParser : IFileParser
{
    private static readonly HashSet<string> SupportedTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".txt" };

    public IReadOnlySet<string> SupportedFileTypes => SupportedTypes;

    public string[] ParseFileWithWords(string filePath)
    {
        using var reader = new StreamReader(filePath);
        var words = new List<string>();
        string? line;
        while ((line = reader.ReadLine()) is not null)
            words.Add(line.Trim());

        return words.ToArray();
    }
}
