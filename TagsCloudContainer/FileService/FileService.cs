using TagsCloudContainer.FileService.Abstractions;

namespace TagsCloudContainer.FileService;

public class FileService : IFileService
{
    private readonly IFileParser _fileParser;

    public FileService(IFileParser fileParser)
    {
        _fileParser = fileParser;
    }

    public string[] GetFileWords(string inputFile)
    {
        var words = _fileParser.ParseFileWithWords(inputFile);
        return words
            .Select(word => word.ToLowerInvariant())
            .ToArray();
    }
}
