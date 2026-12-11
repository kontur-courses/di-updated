namespace TagsCloudContainer.Core.TextReading;

public sealed class TxtTextReader : ITextReader
{
    private const string Extension = ".txt";

    public bool CanRead(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        return string.Equals(Path.GetExtension(filePath), Extension, StringComparison.OrdinalIgnoreCase);
    }

    public IEnumerable<string> ReadWords(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"File '{filePath}' not found", filePath);

        return File.ReadLines(filePath);
    }
}
