using AwesomeAssertions;
using FractalPainting.Infrastructure;

namespace di.Tests;

public class WordStatisticsProviderTests
{
    private readonly WordStatisticsProvider provider = new();

    [Test]
    public void GetWordFrequencies_CountsEachDistinctWord()
    {
        var result = provider.GetWordFrequencies(["кот", "дом", "кот", "лес", "дом", "кот"]);

        result.Should().BeEquivalentTo(new Dictionary<string, int>
        {
            ["кот"] = 3,
            ["дом"] = 2,
            ["лес"] = 1
        });
    }

    [Test]
    public void GetTopWords_OrdersByFrequencyThenAlphabeticallyAndLimitsCount()
    {
        var result = provider.GetTopWords(["лес", "дом", "кот", "лес", "кот", "дом", "кот", "ель"], 3);

        result.Select(pair => pair.Key).Should().Equal("кот", "дом", "лес");
    }

    [Test]
    public void GetTopWords_ReturnsNoWordsForEmptyInput()
    {
        provider.GetTopWords([], 10).Should().BeEmpty();
    }
}
