namespace TagsCloudContainer.FileService.Abstractions;

public interface IFileService
{
    public string[] GetFileWords(string inputFile);
}
