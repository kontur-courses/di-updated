using System.IO.Compression;
using System.Text;
using FluentAssertions;
using TagsCloud.Core.Converters;

namespace TagsCloud.Tests.Converters;

[TestFixture]
public class DocxDocumentConverterTests
{
    private DocxDocumentConverter converter;

    [SetUp]
    public void SetUp()
    {
        converter = new();
    }

    [Test]
    public void SupportedExtensions_ShouldContainDocx()
    {
        converter.SupportedExtensions.Should().ContainSingle().Which.Should().Be(".docx");
    }

    [Test]
    public void Convert_ShouldExtractParagraphsBreaksTabsAndLeaveStreamOpen()
    {
        const string documentXml =
            """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
              <w:body>
                <w:p>
                  <w:r><w:t>Architecture</w:t></w:r>
                </w:p>
                <w:p>
                  <w:r><w:t>Привет</w:t><w:tab/><w:t>Мир</w:t></w:r>
                </w:p>
                <w:p>
                  <w:r><w:t>First</w:t><w:br/><w:t>Second</w:t></w:r>
                </w:p>
              </w:body>
            </w:document>
            """;

        using var stream = CreateDocxStream(documentXml);

        var document = converter.Convert(stream);

        document.Lines.Should().Equal("Architecture", "Привет\tМир", "First", "Second");
        stream.CanRead.Should().BeTrue();
    }

    [Test]
    public void Convert_ShouldIgnoreFieldInstructionsAndDeletedText()
    {
        const string documentXml =
            """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
              <w:body>
                <w:p>
                  <w:r><w:instrText>HYPERLINK "https://example.com"</w:instrText></w:r>
                  <w:r><w:t>VisibleWord</w:t></w:r>
                  <w:del><w:r><w:delText>DeletedWord</w:delText></w:r></w:del>
                </w:p>
              </w:body>
            </w:document>
            """;

        using var stream = CreateDocxStream(documentXml);

        var document = converter.Convert(stream);

        document.Lines.Should().Equal("VisibleWord");
    }

    [Test]
    public void Convert_ShouldNotDuplicateNestedParagraphs()
    {
        const string documentXml =
            """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
              <w:body>
                <w:p>
                  <w:r><w:t>Outer</w:t></w:r>
                  <w:drawing>
                    <w:txbxContent>
                      <w:p><w:r><w:t>Inner</w:t></w:r></w:p>
                    </w:txbxContent>
                  </w:drawing>
                </w:p>
              </w:body>
            </w:document>
            """;

        using var stream = CreateDocxStream(documentXml);

        var document = converter.Convert(stream);

        document.Lines.Should().Equal("Outer", "Inner");
    }

    [Test]
    public void Convert_ShouldThrowInvalidDataException_WhenDocumentXmlIsMissing()
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            var entry = archive.CreateEntry("other.txt");
            using var writer = new StreamWriter(entry.Open());
            writer.Write("not a docx");
        }

        stream.Position = 0;

        var action = () => converter.Convert(stream);

        action.Should().Throw<InvalidDataException>();
    }

    [Test]
    public void Convert_ShouldThrowInvalidDataException_WhenStreamIsNotZipArchive()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("plain text, not zip"));

        var action = () => converter.Convert(stream);

        action.Should().Throw<InvalidDataException>();
    }

    [Test]
    public void Convert_ShouldThrowArgumentNullException_WhenStreamIsNull()
    {
        var action = () => converter.Convert(null!);

        action.Should().Throw<ArgumentNullException>();
    }

    private static MemoryStream CreateDocxStream(string documentXml)
    {
        var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            var entry = archive.CreateEntry("word/document.xml");
            using var writer = new StreamWriter(entry.Open(), Encoding.UTF8);
            writer.Write(documentXml);
        }

        stream.Position = 0;
        return stream;
    }
}
