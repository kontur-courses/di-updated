using System.Text;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Converters;

public class TxtDocumentConverter : IDocumentConverter
{
    private static readonly string[] Extensions = [".txt"];

    public IReadOnlyCollection<string> SupportedExtensions => Extensions;

    public Document Convert(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        using var reader = new StreamReader(
            stream,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true,
            leaveOpen: true);

        var lines = new List<string>();
        while (reader.ReadLine() is string line)
            lines.Add(line);

        return new Document(lines);
    }
}
