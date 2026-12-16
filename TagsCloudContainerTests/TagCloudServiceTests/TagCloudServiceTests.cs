using FluentAssertions;
using TagsCloudContainer.Models;
using TagsCloudContainer.TagCloudService;

namespace TagsCloudContainerTests.TagCloudServiceTests;

public class TagCloudServiceTests
{
    private TagCloudService _tagCloudService;
    private TagCloudSettings _settings = new TagCloudSettings
    {
        FontFamily = "Arial",
        MinFontSize = 10,
        MaxFontSize = 30,
        ImageWidth = 100,
        ImageHeight = 100,
        SpiralStep = 0.5,
        RadiusOffset = 3,
        Indent = 5
    };

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        var wordFrequencyCounter = new WordFrequencyCounter(new Nestor.NestorMorph());
        var fontSizeCalculator = new FontSizeCalculator();
        var wordSizeCalculator = new WordSizeCalculator();
        var wordPlacer = new WordPlacer(new CircularCloudLayouterFactory());
        _tagCloudService = new TagCloudService(wordFrequencyCounter, fontSizeCalculator, wordSizeCalculator, wordPlacer);
    }

    [Test]
    public void GetTagCloudWordRectangles_WhenValidInput_ShouldReturnValidRectangledWords()
    {
        var inputWords = new[] { "пельмени", "чашка", "привет" };
        var result = _tagCloudService.GetTagCloudWordRectangles(inputWords, _settings);
        for (var i = 0; i < inputWords.Length; i++)
        {
            result[i].Word.Should().Be(inputWords[i]);
        }
    }

    [Test]
    public void GetTagCloudWordRectangles_WhenOneWord_ShouldReturnValidRectangleInCenter()
    {
        var inputWords = new[] { "слово" };
        var result = _tagCloudService.GetTagCloudWordRectangles(inputWords, _settings);

        result[0].Word.Should().Be(inputWords[0]);
        result[0].FontSize.Should().Be(20);
        (result[0].Rectangle.X + result[0].Rectangle.Width / 2.0).Should().BeInRange(50 - 1, 50 + 1);
        (result[0].Rectangle.Y + result[0].Rectangle.Height / 2.0).Should().BeInRange(50 - 1, 50 + 1);
    }

    [Test]
    public void GetTagCloudWordRectangles_WhenEmptyInput_ShouldReturnEmptyArray()
    {
        var inputWords = Array.Empty<string>();
        var result = _tagCloudService.GetTagCloudWordRectangles(inputWords, _settings);
        result.Should().BeEmpty();
    }
}
