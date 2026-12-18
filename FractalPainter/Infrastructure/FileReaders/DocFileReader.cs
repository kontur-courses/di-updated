using FractalPainting.Abstractions;
using Spire.Doc;
using Spire.Doc.Documents;

namespace FractalPainting.Infrastructure.FileReaders;

public class DocFileReader : IFileReader
{
    public string[] ReadLines(string path)
    {
        using var document = new Document();
        document.LoadFromFile(path);

        return document
            .Sections
            .Cast<Section>()
            .SelectMany(section => section.Paragraphs.Cast<Paragraph>())
            .Select(paragraph => paragraph.Text)
            .Where(text => !string.IsNullOrWhiteSpace(text))
            .ToArray();
    }
}