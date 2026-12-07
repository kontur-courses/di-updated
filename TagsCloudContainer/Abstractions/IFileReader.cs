namespace TagsCloudContainer.Abstractions;

public interface IFileReader
{
    public FileStream ReadFile(string filePath);
}
