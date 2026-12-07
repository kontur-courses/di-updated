using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer.FileReaders;

public class WordFileParser : IFileParser
{
    private static readonly HashSet<string> SupportedFileTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".doc", ".docx" };

    public bool CanParse(FileStream filePath)
    {
        return SupportedFileTypes.Contains(Path.GetExtension(filePath.Name));
    }

    public string[] ParseFileWithWords(FileStream filePath)
    {
        // TODO: Реализовать парсер для Word файлов
        throw new NotImplementedException();
    }
}
