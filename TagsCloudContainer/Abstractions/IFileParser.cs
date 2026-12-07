namespace TagsCloudContainer.Abstractions;

public interface IFileParser
{
    public bool CanParse(FileStream fileStream);
    public string[] ParseFileWithWords(FileStream fileStream);
}
