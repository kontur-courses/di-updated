using FluentAssertions;
using NUnit.Framework;
using TagsCloudVisualization.Words;

namespace TagsCloudVisualizationTests;

[TestFixture]
public class WordsFilterTests
{
    private readonly WordsFilter filter = new();

    [TestCase("и")]
    [TestCase("в")]
    [TestCase("на")]
    [TestCase("что")]
    [TestCase("он")]
    public void IsKeep_StopWord_ReturnsFalse(string word)
    {
        filter.IsKeep(word).Should().BeFalse();
    }

    [TestCase("кот")]
    [TestCase("собака")]
    [TestCase("программа")]
    public void IsKeep_RegularWord_ReturnsTrue(string word)
    {
        filter.IsKeep(word).Should().BeTrue();
    }

    [Test]
    public void IsKeep_UppercaseStopWord_ReturnsFalse()
    {
        filter.IsKeep("И").Should().BeFalse();
    }

    [Test]
    public void IsKeep_EmptyString_ReturnsFalse()
    {
        filter.IsKeep("").Should().BeFalse();
    }
}