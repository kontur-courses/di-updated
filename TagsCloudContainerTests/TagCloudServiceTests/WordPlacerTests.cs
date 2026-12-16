using FluentAssertions;
using System.Drawing;
using TagsCloudContainer.Models;
using TagsCloudContainer.TagCloudService;

namespace TagsCloudContainerTests.TagCloudServiceTests;

public class WordPlacerTests
{
    private WordPlacer _wordPlacer;
    private CircularCloudLayouterSettings _baseCircularCloudLayouterSettings = new CircularCloudLayouterSettings
    {
        ImageWidth = 100,
        ImageHeight = 100,
        SpiralStep = 0.5,
        RadiusOffset = 3.0,
        Indent = 5
    };

    [OneTimeSetUp]
    public void Setup()
    {
        _wordPlacer = new WordPlacer(new CircularCloudLayouterFactory());
    }

    [Test]
    public void PlaceWords_ReturnsValidResult()
    {
        var inputWords = new SizedWord[]
        {
            new SizedWord("Hello", new Size(100, 50), 1),
            new SizedWord("World", new Size(150, 75), 2)
        };
        var result = _wordPlacer.PlaceWords(inputWords, _baseCircularCloudLayouterSettings);
        result.Should().NotBeNull().And.HaveCount(inputWords.Length).And.AllBeOfType<RectangledWord>();
    }

    [Test]
    public void PlaceWords_ReturnsRectangledWordsWithCorrectProperties()
    {
        var inputWords = new SizedWord[]
        {
            new SizedWord("Test", new Size(80, 40), 10),
            new SizedWord("Word", new Size(120, 60), 20)
        };
        var result = _wordPlacer.PlaceWords(inputWords, _baseCircularCloudLayouterSettings);
        for (var i = 0; i < inputWords.Length; i++)
        {
            result[i].Word.Should().Be(inputWords[i].Word);
            result[i].Rectangle.Size.Should().Be(inputWords[i].Size);
            result[i].FontSize.Should().Be(inputWords[i].FontSize);
        }
    }

    [Test]
    public void PlaceWords_ReturnsRectangledWordsNotIntersects()
    {
        var inputWords = new SizedWord[]
        {
            new SizedWord("Test", new Size(80, 40), 10),
            new SizedWord("Word", new Size(120, 60), 20),
            new SizedWord("111222333", new Size(100, 50), 15),
            new SizedWord("пельмешки", new Size(90, 45), 12)
        };
        var result = _wordPlacer.PlaceWords(inputWords, _baseCircularCloudLayouterSettings);
        for (var i = 0; i < result.Length; i++)
        {
            for (var j = i + 1; j < result.Length; j++)
            {
                result[i].Rectangle.IntersectsWith(result[j].Rectangle).Should().BeFalse();
            }
        }
    }

    [Test]
    public void PlaceWords_EmptyInput_ReturnsEmptyArray()
    {
        var inputWords = Array.Empty<SizedWord>();
        var result = _wordPlacer.PlaceWords(inputWords, _baseCircularCloudLayouterSettings);
        result.Should().BeEmpty();
    }

    [Test]
    public void PlaceWords_ReturnsExpectedRectangledWordInCenter()
    {
        var inputWords = new SizedWord[]
        {
            new SizedWord("привет", new Size(50, 30), 5),
        };
        var result = _wordPlacer.PlaceWords(inputWords, _baseCircularCloudLayouterSettings);
        result[0].Rectangle.Should().BeEquivalentTo(new Rectangle(25, 35, 50, 30));
    }
}
