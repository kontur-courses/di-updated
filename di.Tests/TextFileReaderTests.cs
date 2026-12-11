using FractalPainting.Infrastructure.FileReaders;
using AwesomeAssertions;
using FractalPainting.Abstractions;

namespace di.Tests;

public class TextFileReaderTests
{
    private readonly string _fixtureDirectoryPath = Path.Combine(
        AppContext.BaseDirectory,
        "TestData"
    );

    private const string TxtFileName = "lowercase_words.txt";
    private const string DocFileName = "test.doc";
    private const string DocxFileName = "test.docx";
    
    [Test]
    public void TxtFileReader_ReadsFileLinesCorrectly()
    {
        var txtReader = new TxtFileReader();
        var expected = new[] { "qwe", "rty", "uio", "asd", "fgh" };
        AssertReaderReadsLinesCorrectly(txtReader, TxtFileName, expected);
    }
    
    [Test]
    public void DocxFileReader_ReadsFileLinesCorrectly()
    {
        var docxReader = new DocxFileReader();
        var expected = new[] { "qwe", "rty", "uio", "asd", "fgh" };
        AssertReaderReadsLinesCorrectly(docxReader, DocxFileName, expected);
    }
    
    [Test]
    public void DocFileReader_ReadsFileLinesCorrectly()
    {
        var docReader = new DocFileReader();
        var expected = new[] { "qwe", "rty", "uio", "asd", "fgh" };
        AssertReaderReadsLinesCorrectly(docReader, DocFileName, expected);
    }
    
    private void AssertReaderReadsLinesCorrectly(
        IFileReader reader,
        string fileName,
        string[] expected)
    {
        var filePath = Path.Combine(_fixtureDirectoryPath, fileName);

        var result = reader.ReadLines(filePath);

        result.Should().BeEquivalentTo(
            expected,
            options => options.WithStrictOrdering()
        );
    }
}