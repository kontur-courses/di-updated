using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.TextReading;

namespace TagsCloudContainer.Tests.TextReading;

[TestFixture]
public class TxtTextReaderTests
{
    private readonly TxtTextReader reader = new();
    private string filePath = null!;

    [SetUp]
    public void SetUp()
    {
        filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.txt");
    }

    [TearDown]
    public void TearDown()
    {
        File.Delete(filePath);
    }

    [Test]
    public void ReadWords_ShouldReturnLinesInOriginalOrderAndCase_Test()
    {
        File.WriteAllLines(filePath, ["Облако", "тегов", "ОБЛАКО"]);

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
}
