using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Reading;

namespace TagsCloudContainer.Tests.Reading;

[TestFixture]
public class TxtTextReader_Tests
{
    private readonly TxtTextReader reader = new();
    private string tempDirectory = null!;

    [SetUp]
    public void SetUp()
    {
        tempDirectory = Path.Combine(Path.GetTempPath(), $"TagsCloudTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDirectory);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(tempDirectory))
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Test]
    public void SupportedExtensions_ContainsTxt()
    {
        reader.SupportedExtensions.Should().Contain(".txt");
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Read_EmptyOrWhitespacePath_ThrowsArgumentException(string invalidPath)
    {
        var act = () => reader.Read(invalidPath);

        act.Should().Throw<ArgumentException>();
    }

    [Test]
    public void Read_NonExistentFile_ThrowsFileNotFoundException()
    {
        var missingPath = Path.Combine(tempDirectory, "missing.txt");

        var act = () => reader.Read(missingPath);

        act.Should().Throw<FileNotFoundException>();
    }

    [Test]
    public void Read_ExistingUtf8File_ReturnsExactContent()
    {
        var filePath = Path.Combine(tempDirectory, "words.txt");
        var expected = "Облако\nтегов\nCloud";
        File.WriteAllText(filePath, expected);

        var actual = reader.Read(filePath);

        actual.Should().Be(expected);
    }
}
