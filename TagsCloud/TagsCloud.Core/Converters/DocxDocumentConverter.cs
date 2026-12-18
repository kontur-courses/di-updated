using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Converters;

public class DocxDocumentConverter : IDocumentConverter
{
    private const string DocumentEntryPath = "word/document.xml";
    private static readonly string[] Extensions = [".docx"];

    public IReadOnlyCollection<string> SupportedExtensions => Extensions;

    public Document Convert(Stream stream)
    {
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);

        var documentEntry = archive.Entries.FirstOrDefault(entry =>
            string.Equals(entry.FullName.Replace('\\', '/'), DocumentEntryPath, StringComparison.OrdinalIgnoreCase));

        if (documentEntry is null)
            throw new InvalidDataException($"Invalid DOCX document: '{DocumentEntryPath}' entry not found.");

        using var entryStream = documentEntry.Open();
        var document = XDocument.Load(entryStream);
        var lines = ExtractParagraphLines(document.Root);

        return new Document(lines);
    }

    private static List<string> ExtractParagraphLines(XElement? root)
    {
        if (root is null)
            return [];

        var lines = new List<string>();

        foreach (var paragraph in root.Descendants().Where(element => element.Name.LocalName == "p"))
            AppendParagraphLines(paragraph, lines);

        return lines;
    }

    private static void AppendParagraphLines(XElement paragraph, List<string> lines)
    {
        var currentLine = new StringBuilder();

        AppendInlineContent(paragraph, currentLine, lines);
        lines.Add(currentLine.ToString());
    }

    private static void AppendInlineContent(XElement container, StringBuilder currentLine, List<string> lines)
    {
        foreach (var child in container.Elements())
        {
            switch (child.Name.LocalName)
            {
                case "p":
                    continue;
                case "t":
                    currentLine.Append(child.Value);
                    break;
                case "tab":
                    currentLine.Append('\t');
                    break;
                case "br":
                case "cr":
                    lines.Add(currentLine.ToString());
                    currentLine.Clear();
                    break;
                default:
                    AppendInlineContent(child, currentLine, lines);
                    break;
            }
        }
    }
}
