using FluentAssertions;
using TagsCloud.Core.Models;
using TagsCloud.Core.WordPreprocessing;

namespace TagsCloud.Tests.WordPreprocessing;

[TestFixture]
public class WordFrequencyCounterTests
{
    private WordFrequencyCounter counter;

    [SetUp]
    public void SetUp()
    {
        counter = new();
    }

    [Test]
    public void Count_ShouldGroupDuplicatesAndSortByFrequencyDescThenWordAsc()
    {
        var tokens = new[]
        {
            new WordToken("beta"),
            new WordToken("alpha"),
            new WordToken("gamma"),
            new WordToken("alpha"),
            new WordToken("beta"),
            new WordToken("delta"),
            new WordToken("delta"),
            new WordToken("delta")
        };

        var result = counter.Count(tokens);

        result.Should().Equal(
            new WordFrequency("delta", 3),
            new WordFrequency("alpha", 2),
            new WordFrequency("beta", 2),
            new WordFrequency("gamma", 1));
    }

    [Test]
    public void Count_ShouldReturnEmpty_WhenNoTokensProvided()
    {
        var result = counter.Count([]);

        result.Should().BeEmpty();
    }

    [Test]
    public void Count_ShouldThrowArgumentNullException_WhenTokensIsNull()
    {
        var action = () => counter.Count(null!);

        action.Should().Throw<ArgumentNullException>();
    }
}
