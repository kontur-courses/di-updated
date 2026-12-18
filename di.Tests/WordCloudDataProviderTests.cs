using AwesomeAssertions;
using FractalPainting.Abstractions;
using FractalPainting.Domain;
using FractalPainting.Infrastructure;

namespace di.Tests;

public class WordCloudDataProviderTests
{
    [Test]
    public void ProcessFileToWordsWithSize_ScalesSizesBetweenConfiguredBounds()
    {
        var provider = CreateProvider("кот", "дом", "лес", "кот", "дом", "кот", "кот");

        var result = provider.ProcessFileToWordsWithSize("words.txt", 12, 72);

        result.Should().Equal(new SizedWord("кот", 72), new("дом", 32), new("лес", 12));
    }

    [Test]
    public void ProcessFileToWordsWithSize_UsesMaximumSizeWhenFrequenciesAreEqual()
    {
        var provider = CreateProvider("кот", "дом");

        var result = provider.ProcessFileToWordsWithSize("words.txt", 12, 72);

        result.Should().Equal(new SizedWord("дом", 72), new("кот", 72));
    }

    [Test]
    public void ProcessFileToWordsWithSize_ReturnsNoWordsForEmptyInput()
    {
        var provider = CreateProvider();

        provider.ProcessFileToWordsWithSize("words.txt", 12, 72).Should().BeEmpty();
    }

    private static WordCloudDataProvider CreateProvider(params string[] words) =>
        new(new InMemoryFileReader(words), new FileTextProcessor([], []), new WordStatisticsProvider());

    private sealed class InMemoryFileReader(string[] words) : IFileReader
    {
        public string[] ReadLines(string path) => words;
    }
}
