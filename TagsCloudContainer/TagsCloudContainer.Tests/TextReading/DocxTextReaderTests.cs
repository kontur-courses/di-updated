using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.TextReading;

namespace TagsCloudContainer.Tests.TextReading;

[TestFixture]
public class DocxTextReaderTests
{
    private readonly DocxTextReader reader = new();
    private string filePath = null!;

    [SetUp]
    public void SetUp()
    {
        filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.docx");
    }

    [TearDown]
    public void TearDown()
    {
        File.Delete(filePath);
    }

    [Test]
    public void ReadWords_ShouldReturnParagraphsInOriginalOrderAndCase_Test()
    {
        CreateDocument("Облако", "тегов", "ОБЛАКО");

        reader
            .ReadWords(filePath)
            .Should()
            .Equal("Облако", "тегов", "ОБЛАКО");
    }

    [Test]
    public void ReadWords_ShouldThrow_WhenFileDoesNotExist_Test()
    {
        var read = () => reader.ReadWords(filePath);

        read
            .Should()
            .Throw<FileNotFoundException>()
            .WithMessage($"File '{filePath}' not found");
    }

    private void CreateDocument(params string[] paragraphs)
    {
        using var document = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
        var mainPart = document.AddMainDocumentPart();
        var body = new Body(paragraphs.Select(text => new Paragraph(new Run(new Text(text)))));
        mainPart.Document = new Document(body);
    }
}
