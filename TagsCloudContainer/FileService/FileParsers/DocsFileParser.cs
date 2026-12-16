using System.IO.Compression;
using System.Xml.Linq;
using TagsCloudContainer.FileService.Abstractions;

namespace TagsCloudContainer.FileService.FileParsers;

public class DocsFileParser : IFileParser
{
    private static readonly XNamespace WordNamespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
    private static readonly HashSet<string> SupportedTypes = new(StringComparer.OrdinalIgnoreCase) { ".docx" };

    public IReadOnlySet<string> SupportedFileTypes => SupportedTypes;

    public string[] ParseFileWithWords(string filePath)
    {
        using var archive = ZipFile.OpenRead(filePath);
        var documentEntry = archive.GetEntry("word/document.xml")
            ?? throw new InvalidDataException("В DOCX-файле отсутствует word/document.xml.");
        using var documentStream = documentEntry.Open();
        var document = XDocument.Load(documentStream);

        return document
            .Descendants(WordNamespace + "t")
            .Select(t => t.Value)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .SelectMany(text => text.Split(new char[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            .ToArray();
    }
}
