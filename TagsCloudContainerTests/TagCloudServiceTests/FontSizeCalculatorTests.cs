using FluentAssertions;
using TagsCloudContainer.Models;
using TagsCloudContainer.TagCloudService;

namespace TagsCloudContainerTests.TagCloudServiceTests;

public class FontSizeCalculatorTests
{
    private FontSizeCalculator _fontSizeCalculator;


    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _fontSizeCalculator = new FontSizeCalculator();
    }

    [Test]
    public void CalculateWordsFonts_ReturnsExpectedFontSizes()
    {
        var inputWords = new Dictionary<string, int>
        {
            { "word1", 1 },
            { "word2", 2 },
            { "word3", 3 }
        };
        var expectedFontSizes = new FontSizedWord[3]
        {
            new FontSizedWord("word1", 10),
            new FontSizedWord("word2", 20),
            new FontSizedWord("word3", 30)
        };
        var actualFontSizes = _fontSizeCalculator.CalculateWordsFonts(inputWords, 10, 30);
        actualFontSizes.Should().BeEquivalentTo(expectedFontSizes);
    }

    [Test]
    public void CalculateWordsFonts_WhenFrequencyEqualsOne_ReturnsMiddleFontSizes()
    {
        var inputWords = new Dictionary<string, int>
        {
            { "word1", 5 },
            { "word2", 5 },
            { "word3", 5 }
        };
        var expectedFontSizes = new FontSizedWord[3]
        {
            new FontSizedWord("word1", 20),
            new FontSizedWord("word2", 20),
            new FontSizedWord("word3", 20)
        };
        var actualFontSizes = _fontSizeCalculator.CalculateWordsFonts(inputWords, 10, 30);
        actualFontSizes.Should().BeEquivalentTo(expectedFontSizes);
    }


    [Test]
    public void CalculateWordsFonts_EmptyInput_ReturnsEmptyArray()
    {
        var inputWords = new Dictionary<string, int>();
        var actualFontSizes = _fontSizeCalculator.CalculateWordsFonts(inputWords, 10, 30);
        actualFontSizes.Should().BeEmpty();
    }
}
