using FluentAssertions;
using TagsCloud.Text.WordProcessing;

namespace TagsCloud.Text.Tests.WordProcessing;

[TestFixture]
public class WordFrequencyCounterTests
{
    [Test]
    public void CountFrequencies_ShouldReturnCorrectFrequencies()
    {
        var words = new[] { "apple", "banana", "apple", "orange", "banana", "apple" };
        var expectedFrequencies = new List<WordFrequency>
        {
            new("apple", 3),
            new("banana", 2),
            new("orange", 1)
        };

        var result = WordFrequencyCounter.Count(words);

        result.Should().BeEquivalentTo(expectedFrequencies);
    }
}