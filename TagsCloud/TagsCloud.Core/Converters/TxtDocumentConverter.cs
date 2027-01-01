using TagsCloud.Core.Models;

namespace TagsCloud.Core.Converters;

public class TxtDocumentConverter : IDocumentConverter
{
    public IReadOnlyCollection<string> SupportedExtensions { get; } = [".txt"];

    public Document Convert(Stream stream) =>
        new(StreamDocumentReader.ReadLines(stream));
}
