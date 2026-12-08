using Autofac.Features.Indexed;

namespace TagsCloud.Text.WordReading;

public class FileWordReader(IIndex<string, IWordReader> readers) : IWordReader
{
    public IEnumerable<string> ReadWords(string filePath)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();

        return readers.TryGetValue(extension, out var reader)
            ? reader.ReadWords(filePath)
            : throw new NotSupportedException($"File extension {extension} is not supported");
    }
}