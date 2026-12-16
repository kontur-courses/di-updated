using FluentAssertions;
using TagsCloudContainer.TagCloudService;

namespace TagsCloudContainerTests.TagCloudServiceTests;

public class WordFrequencyCounterTests
{
    private WordFrequencyCounter _wordFrequencyCounter;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _wordFrequencyCounter = new WordFrequencyCounter(new Nestor.NestorMorph());
    }

    [Test]
    public void CountWordFrequencies_ReturnsExpectedFrequencies()
    {
        var words = new[] { "пять", "три", "два", "пять", "два", "два" };
        var expectedFrequencies = new Dictionary<string, int>
        {
            ["пять"] = 2,
            ["три"] = 1,
            ["два"] = 3
        };
        var actualFrequencies = _wordFrequencyCounter.CountWordFrequencies(words);
        actualFrequencies.Should().BeEquivalentTo(expectedFrequencies);
    }

    [Test]
    public void CountWordFrequencies_IgnoresBoringWords()
    {
        var words = new[] { "и", "он", "пять", "три", "два", "вы", "пять", "два", "два" };
        var expectedFrequencies = new Dictionary<string, int>
        {
            ["пять"] = 2,
            ["три"] = 1,
            ["два"] = 3
        };
        var actualFrequencies = _wordFrequencyCounter.CountWordFrequencies(words);
        actualFrequencies.Should().BeEquivalentTo(expectedFrequencies);
    }

    [Test]
    public void CountWordFrequencies_ReturnsEmptyDictionaryForNullInput()
    {
        string[] words = null;
        var actualFrequencies = _wordFrequencyCounter.CountWordFrequencies(words);
        actualFrequencies.Should().BeEmpty();
    }

    [Test]
    public void CountWordFrequencies_ReturnsEmptyDictionaryForEmptyInput()
    {
        var words = Array.Empty<string>();
        var actualFrequencies = _wordFrequencyCounter.CountWordFrequencies(words);
        actualFrequencies.Should().BeEmpty();
    }

    [Test]
    public void CountWordFrequencies_ReturnsEmptyDictionaryForInputWithOnlyBoringWords()
    {
        var words = new[] { "и", "он", "вы" };
        var actualFrequencies = _wordFrequencyCounter.CountWordFrequencies(words);
        actualFrequencies.Should().BeEmpty();
    }

    [Test]
    public void CountWordFrequencies_IgnoresEmptyAndWhitespaceWords()
    {
        var words = new[] { "пять", "три", " ", "", "два", "\t  \n", "пять", "два", "два", string.Empty };
        var expectedFrequencies = new Dictionary<string, int>
        {
            ["пять"] = 2,
            ["три"] = 1,
            ["два"] = 3
        };
        var actualFrequencies = _wordFrequencyCounter.CountWordFrequencies(words);
        actualFrequencies.Should().BeEquivalentTo(expectedFrequencies);
    }

    [Test]
    public void CountWordFrequencies_IgnoresNullWords()
    {
        var words = new[] { "пять", "три", null, "два", "пять", null, "два", "два" };
        var expectedFrequencies = new Dictionary<string, int>
        {
            ["пять"] = 2,
            ["три"] = 1,
            ["два"] = 3
        };
        var actualFrequencies = _wordFrequencyCounter.CountWordFrequencies(words);
        actualFrequencies.Should().BeEquivalentTo(expectedFrequencies);
    }
}
