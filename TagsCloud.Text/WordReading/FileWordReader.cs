using Autofac.Features.Indexed;

namespace TagsCloud.Text.WordReading;

public class FileWordReader(IIndex<string, IWordReader> readers) : IWordReader
{
    public IEnumerable<string> Read(string filePath)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();

        return readers.TryGetValue(extension, out var reader)
            ? reader.Read(filePath)
            : throw new NotSupportedException($"File extension {extension} is not supported");
    }
}