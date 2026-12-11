using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using FractalPainting.Abstractions;

namespace FractalPainting.Infrastructure.FileReaders;

public class DocxFileReader : IFileReader
{
    public string[] ReadLines(string path)
    {
        using var document = WordprocessingDocument.Open(path, false);

        var body = document.MainDocumentPart?.Document?.Body;

        if (body is null)
            return [];

        return body
            .Descendants<Paragraph>()
            .Select(paragraph => paragraph.InnerText)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToArray();
    }
}