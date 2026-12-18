using FluentAssertions;
using NUnit.Framework;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.Words;

namespace TagsCloudVisualizationTests;

[TestFixture]
public class FrequencyCounterTests
{
    private string filePath = "";
    private FrequencyCounter counter = null!;

    [SetUp]
    public void Setup()
    {
        filePath = Path.GetTempFileName();
        counter = new FrequencyCounter(new TxtFileWordParser(), new WordsFilter());
    }

    [TearDown]
    public void TearDown() => File.Delete(filePath);

    [Test]
    public void Count_EmptyFile_ReturnsEmpty()
    {
        File.WriteAllLines(filePath, Array.Empty<string>());

        counter.Count(filePath).Should().BeEmpty();
    }

    [Test]
    public void Count_WhenDuplicates_ReturnsAggregatedCounts()
    {
        File.WriteAllLines(filePath, ["кот", "кот", "пёс"]);

        counter.Count(filePath).Should().Equal(
            new WordFrequency("кот", 2),
            new WordFrequency("пёс", 1));
    }

    [Test]
    public void Count_ReturnsSortedByDescendingCount()
    {
        File.WriteAllLines(filePath, ["a", "b", "b", "c", "c", "c"]);

        var result = counter.Count(filePath);

        result.Select(w => w.Count).Should().BeInDescendingOrder();
    }

    [Test]
    public void Count_WhenStopWords_ExcludesThem()
    {
        File.WriteAllLines(filePath, ["кот", "и", "кот", "в"]);

        counter.Count(filePath).Should().Equal(new WordFrequency("кот", 2));
    }

    [Test]
    public void Count_WhenMixedCase_NormalizesToLowercase()
    {
        File.WriteAllLines(filePath, ["КОТ", "кот", "Кот"]);

        counter.Count(filePath).Should().Equal(new WordFrequency("кот", 3));
    }
}