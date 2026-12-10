namespace TagsCloudContainer.Core.Reading;

public class TextReaderProvider : ITextReaderProvider
{
    private readonly Dictionary<string, ITextReader> readersByExtension;

    public TextReaderProvider(IEnumerable<ITextReader> readers)
    {
        readersByExtension = new Dictionary<string, ITextReader>(StringComparer.OrdinalIgnoreCase);

        foreach (var reader in readers)
        {
            foreach (var extension in reader.SupportedExtensions)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(extension);
                readersByExtension[extension] = reader;
            }
        }
    }

    public ITextReader GetReader(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var extension = Path.GetExtension(filePath);
        if (!readersByExtension.TryGetValue(extension, out var reader))
        {
            throw new NotSupportedException($"Unsupported input file format: '{extension}'.");
        }

        return reader;
    }
}
