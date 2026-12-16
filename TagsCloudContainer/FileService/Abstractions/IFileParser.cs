namespace TagsCloudContainer.FileService.Abstractions;

public interface IFileParser
{
    IReadOnlySet<string> SupportedFileTypes { get; }
    public string[] ParseFileWithWords(string filePath);
}
