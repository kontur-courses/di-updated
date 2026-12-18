using TagsCloud.Core.Models;

namespace TagsCloud.Core.Converters;

public class TxtDocumentConverter : IDocumentConverter
{
    private static readonly string[] Extensions = [".txt"];

    public IReadOnlyCollection<string> SupportedExtensions => Extensions;

    public Document Convert(Stream stream) =>
        new(StreamDocumentReader.ReadLines(stream));
}
