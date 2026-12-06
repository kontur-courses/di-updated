using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Frequencies;

namespace TagsCloudContainer.Tests.Frequencies;

[TestFixture]
public class WordFrequencyCounterTests
{
    private readonly WordFrequencyCounter counter = new();

    [Test]
    public void Count_ShouldReturnEachWordOnce_WithNumberOfOccurrences_Test()
    {
        var frequencies = counter.Count(["облако", "тег", "облако"]);

        frequencies
            .Should()
            .BeEquivalentTo([new WordFrequency("облако", 2), new WordFrequency("тег", 1)]);
    }

    [Test]
    public void Count_ShouldSortByCountDescending_Test()
    {
        var frequencies = counter.Count(["c", "b", "b", "a", "a", "a"]);

        frequencies
            .Select(frequency => frequency.Word)
            .Should()
            .Equal("a", "b", "c");
    }
}
