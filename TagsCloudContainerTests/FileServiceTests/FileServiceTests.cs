using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using FluentAssertions;
using TagsCloudContainer.FileService;
using TagsCloudContainer.FileService.FileParsers;

namespace TagsCloudContainerTests.FileServiceTests;

public class FileServiceTests
{
    private FileService _fileService;
    private string _testFileDir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "TestFiles");

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        Directory.CreateDirectory(_testFileDir);
        var txtParser = new TxtFileParser();
        var docsParser = new DocsFileParser();
        var compositeParser = new CompositeFileParser([txtParser, docsParser]);
        _fileService = new FileService(compositeParser);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        if (Directory.Exists(_testFileDir))
            Directory.Delete(_testFileDir, true);
    }

    [TearDown]

    public void TearDown()
    {
        if (File.Exists(Path.Combine(_testFileDir, "input.txt")))
            File.Delete(Path.Combine(_testFileDir, "input.txt"));
        if (File.Exists(Path.Combine(_testFileDir, "input.docx")))
            File.Delete(Path.Combine(_testFileDir, "input.docx"));
    }

    private void CreateTxtTestFileWithContent(string[] contentWords)
    {
        var testFilePath = Path.Combine(_testFileDir, "input.txt");
        File.WriteAllText(testFilePath, string.Join(Environment.NewLine, contentWords));
    }

    private void CreateDocxTestFileWithContent(string[] words)
    {
        var testFilePath = Path.Combine(_testFileDir, "input.docx");
        using var wordDocument = WordprocessingDocument.Create(testFilePath, WordprocessingDocumentType.Document);
        var mainPart = wordDocument.AddMainDocumentPart();
        mainPart.Document = new Document();
        var body = mainPart.Document.AppendChild(new Body());
        foreach (string word in words)
        {
            Paragraph para = body.AppendChild(new Paragraph());
            Run run = para.AppendChild(new Run());
            run.AppendChild(new Text(word ?? string.Empty));
        }
        mainPart.Document.Save();
    }

    [Test]
    public void GetFileWords_ReturnsExpectedLowerWords()
    {
        var inputWords = new[] { "cloud", "tags", "контур", "пельмешки" };
        CreateTxtTestFileWithContent(inputWords);
        CreateDocxTestFileWithContent(inputWords);
        _fileService.GetFileWords("TestFiles/input.txt").Should().BeEquivalentTo(inputWords);
        _fileService.GetFileWords("TestFiles/input.docx").Should().BeEquivalentTo(inputWords);
    }

    [Test]
    public void GetFileWords_WhenInputNotLower_ReturnsExpectedLowerWords()
    {
        var inputWords = new[] { "CloUd", "TAAAAGS", "контур", "пельМЕшки", "ABcАбв" };
        var expectedWords = new[] { "cloud", "taaaags", "контур", "пельмешки", "abcабв" };
        CreateTxtTestFileWithContent(inputWords);
        CreateDocxTestFileWithContent(inputWords);
        _fileService.GetFileWords("TestFiles/input.txt").Should().BeEquivalentTo(expectedWords);
        _fileService.GetFileWords("TestFiles/input.docx").Should().BeEquivalentTo(expectedWords);
    }

    [Test]
    public void GetFileWords_WhenFileDoesNotExist_ThrowsException()
    {
        Action txtAct = () => _fileService.GetFileWords("input.txt");
        Action docxAct = () => _fileService.GetFileWords("input.docx");
        txtAct.Should().Throw<FileNotFoundException>();
        docxAct.Should().Throw<FileNotFoundException>();
    }

    [Test]
    public void GetFileWords_WhenFileIsEmpty_ReturnsEmptyArray()
    {
        CreateTxtTestFileWithContent(Array.Empty<string>());
        CreateDocxTestFileWithContent(Array.Empty<string>());
        _fileService.GetFileWords("TestFiles/input.txt").Should().BeEmpty();
        _fileService.GetFileWords("TestFiles/input.docx").Should().BeEmpty();
    }
}
