namespace TagsCloudContainer.Core.Reading;

public interface ITextReaderProvider
{
    ITextReader GetReader(string filePath);
}
