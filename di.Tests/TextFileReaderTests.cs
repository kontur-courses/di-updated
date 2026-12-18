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
    
    [Test]
    public void TxtFileReader_PreservesOriginalCase()
    {
        AssertReaderReadsLinesCorrectly(new TxtFileReader(), "random_case_words.txt",
            ["ABcd", "EFGF", "asdqqwe", "ABCcdeFGE"]);
    }

    [Test]
    public void DocFileReader_SkipsBlankParagraphsAndPreservesDuplicates()
    {
        AssertReaderReadsLinesCorrectly(new DocFileReader(), "paragraphs.doc", ["Кот", "Дом", "Кот"]);
    }

    [Test]
    public void DocxFileReader_SkipsBlankParagraphsAndPreservesDuplicates()
    {
        AssertReaderReadsLinesCorrectly(new DocxFileReader(), "paragraphs.docx", ["Кот", "Дом", "Кот"]);
    }

    private static IEnumerable<TestCaseData> MissingFileCases()
    {
        yield return new TestCaseData(new TxtFileReader(), "missing.txt");
        yield return new TestCaseData(new DocxFileReader(), "missing.docx");
    }

    [TestCaseSource(nameof(MissingFileCases))]
    public void ReadLines_ThrowsFileNotFoundExceptionForMissingFile(IFileReader reader, string fileName)
    {
        var path = Path.Combine(_fixtureDirectoryPath, fileName);

        Assert.Throws<FileNotFoundException>(() => reader.ReadLines(path));
    }

    [Test]
    public void DocFileReader_ReportsMissingFilePath()
    {
        var path = Path.Combine(_fixtureDirectoryPath, "missing.doc");
        var reader = new DocFileReader();

        var error = Assert.Catch(() => reader.ReadLines(path));

        error!.Message.Should().Contain(path);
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
