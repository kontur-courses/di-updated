namespace TagsCloudContainer.Core.Reading;

public interface ITextReader
{
    IReadOnlyCollection<string> SupportedExtensions { get; }

    string Read(string filePath);
}
