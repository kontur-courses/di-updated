using FluentAssertions;
using System.Drawing;
using TagsCloudContainer.Models;
using TagsCloudContainer.TagCloudService;

namespace TagsCloudContainerTests.TagCloudServiceTests;

public class WordSizeCalculatorTests
{
    private WordSizeCalculator _wordSizeCalculator;
    [OneTimeSetUp]
    public void Setup()
    {
        _wordSizeCalculator = new WordSizeCalculator();
    }

    [Test]
    public void CalculateWordsSizes_ReturnsExpectedSizes()
    {
        var input = new FontSizedWord[]
        {
            new FontSizedWord("Hello", 12),
            new FontSizedWord("World", 16),
            new FontSizedWord("111222333", 20)
        };

        var sizedWords = _wordSizeCalculator.CalculateWordsSizes(input, "Arial");
        sizedWords[0].Size.Should().Be(new Size(28, 14));
        sizedWords[1].Size.Should().Be(new Size(42, 18));
        sizedWords[2].Size.Should().Be(new Size(101, 23));
    }

    [Test]
    public void CalculateWordsSizes_EmptyInput_ReturnsEmptyArray()
    {
        var input = Array.Empty<FontSizedWord>();
        var sizedWords = _wordSizeCalculator.CalculateWordsSizes(input, "Arial");
        sizedWords.Should().BeEmpty();
    }

    [Test]
    public void CalculateWordsSizes_NullInput_ThrowsArgumentNullException()
    {
        Action act = () => _wordSizeCalculator.CalculateWordsSizes(null, "Arial");
        act.Should().Throw<NullReferenceException>();
    }

    [Test]
    public void CalculateWordsSizes_WhenCalibriFontIsUsed_ReturnsValidSizes()
    {
        var input = new FontSizedWord[]
        {
            new FontSizedWord("Hello", 12),
            new FontSizedWord("World", 16),
            new FontSizedWord("111222333", 20)
        };

        var sizedWords = _wordSizeCalculator.CalculateWordsSizes(input, "Calibri");
        sizedWords.Should().NotBeNull().And.HaveCount(input.Length).And.AllBeOfType<SizedWord>();
    }
}
