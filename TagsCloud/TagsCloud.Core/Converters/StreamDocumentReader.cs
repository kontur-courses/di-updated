using System.Text;

namespace TagsCloud.Core.Converters;

internal static class StreamDocumentReader
{
    public static List<string> ReadLines(Stream stream)
    {
        using var reader = CreateReader(stream);

        var lines = new List<string>();

        while (reader.ReadLine() is string line)
            lines.Add(line);

        return lines;
    }

    public static string ReadAllText(Stream stream)
    {
        using var reader = CreateReader(stream);
        return reader.ReadToEnd();
    }

    private static StreamReader CreateReader(Stream stream) => new(
        stream,
        Encoding.UTF8,
        detectEncodingFromByteOrderMarks: true,
        leaveOpen: true);
}
