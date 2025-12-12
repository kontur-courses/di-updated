using FluentAssertions;
using TagCloudContainer;

namespace TagCloudContainerTests;

public class TxtFileReaderTests
{
    private TxtFileReader _reader;
    private string _testFilePath;

    [SetUp]
    public void Setup()
    {
        _reader = new TxtFileReader();
        _testFilePath = Path.GetTempFileName();
    }

    [TearDown]
    public void Cleanup()
    {
        if (File.Exists(_testFilePath))
            File.Delete(_testFilePath);
    }

    [Test]
    public void ReadAllWords_ShouldReturnCorrectWords_FromFileWithOneWordPerLine()
    {
        var content = "Apple\nBanana\nOrange";
        File.WriteAllText(_testFilePath, content);

        var words = _reader.ReadAllWords(_testFilePath).ToList();

        words.Should().HaveCount(3);
        words.Should().ContainInOrder("Apple", "Banana", "Orange");
    }

    [Test]
    public void ReadAllWords_ShouldIgnoreEmptyLines_AndWhiteSpaceLines()
    {
        var content = "Word1\n\n   \nWord2";
        File.WriteAllText(_testFilePath, content);

        var words = _reader.ReadAllWords(_testFilePath).ToList();

        words.Should().HaveCount(2);
        words.Should().ContainInOrder("Word1", "Word2");
    }

    [Test]
    public void ReadAllWords_ShouldThrowFileNotFoundException_WhenFileDoesNotExist()
    {
        var nonExistentPath = "non_existent_file.txt";

        Action act = () => _reader.ReadAllWords(nonExistentPath).ToList();

        act.Should().Throw<FileNotFoundException>()
            .WithMessage($"Файл не найден: {nonExistentPath}");
    }
}