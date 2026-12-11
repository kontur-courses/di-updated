using FluentAssertions;
using TagsCloud.Core.Converters;
using TagsCloud.Core.Models;

namespace TagsCloud.Tests.Converters;

[TestFixture]
public class FileDocumentLoaderTests
{
    private string tempDir;

    [SetUp]
    public void SetUp()
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"tagscloud-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(tempDir))
            Directory.Delete(tempDir, recursive: true);
    }

    [Test]
    public void Load_ShouldSelectConverterIgnoringExtensionCaseAndLeadingDot()
    {
        var filePath = Path.Combine(tempDir, "SAMPLE.TXT");
        File.WriteAllText(filePath, "alpha\nbeta");
        var loader = new FileDocumentLoader([new TxtDocumentConverter()]);

        var document = loader.Load(filePath);

        document.Lines.Should().Equal("alpha", "beta");
    }

    [Test]
    public void Load_ShouldUseCustomConverter_WithoutModifyingLoader()
    {
        var filePath = Path.Combine(tempDir, "notes.custom");
        File.WriteAllText(filePath, "ignored");
        var expected = new Document(["custom-line"]);
        var loader = new FileDocumentLoader([new StubConverter(["custom"], expected)]);

        var document = loader.Load(filePath);

        document.Should().Be(expected);
    }

    [Test]
    public void Load_ShouldThrowFileNotFoundException_WhenFileDoesNotExist()
    {
        var loader = new FileDocumentLoader([new TxtDocumentConverter()]);
        var missingPath = Path.Combine(tempDir, "missing.txt");

        var action = () => loader.Load(missingPath);

        action.Should().Throw<FileNotFoundException>();
    }

    [TestCase("file.pdf")]
    [TestCase("filewithoutext")]
    public void Load_ShouldThrowNotSupportedException_WhenExtensionIsUnsupported(string fileName)
    {
        var filePath = Path.Combine(tempDir, fileName);
        File.WriteAllText(filePath, "content");
        var loader = new FileDocumentLoader([new TxtDocumentConverter()]);

        var action = () => loader.Load(filePath);

        action.Should().Throw<NotSupportedException>();
    }

    [Test]
    public void Constructor_ShouldThrowArgumentException_WhenDuplicateExtensionsRegistered()
    {
        var stub1 = new StubConverter([".txt"], new Document([]));
        var stub2 = new StubConverter(["TXT"], new Document([]));

        var action = () => new FileDocumentLoader([stub1, stub2]);

        action.Should().Throw<ArgumentException>();
    }

    private class StubConverter(IReadOnlyCollection<string> extensions, Document result) : IDocumentConverter
    {
        public IReadOnlyCollection<string> SupportedExtensions => extensions;

        public Document Convert(Stream stream) => result;
    }
}
