using System;
using System.Collections.Generic;
using NUnit.Framework;
using TagsCloudContainer.Application.Words;
using TagsCloudContainer.Application.Words.Filtering;
using TagsCloudContainer.Application.Words.Normalization;

namespace TagsCloudContainer.Tests.Words;

[TestFixture]
public class WordFrequencyAnalyzerTests
{
    [Test]
    public void ShouldNormalizeWordsAndCountTheirFrequency_WhenWordsHaveDifferentCasingAndWhitespace()
    {
        var expected = new[]
        {
            new WordFrequency("csharp", 3),
            new WordFrequency("dotnet", 2)
        };

        var analyzer = CreateAnalyzer();

        var result = analyzer.Analyze(new[]
        {
            " CSharp ",
            "csharp",
            "CSharp",
            " DotNet ",
            "dotnet",
            "",
            "   "
        });

        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void ShouldExcludeStopWords_WhenWordsMatchStopWords()
    {
        var analyzer = CreateAnalyzer(new[] { "и", "в" });

        var result = analyzer.Analyze(new[]
        {
            " И ",
            "кот",
            "в",
            "кот",
            "собака"
        });

        var expected = new[]
        {
            new WordFrequency("кот", 2),
            new WordFrequency("собака", 1)
        };

        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void ShouldSortWordsByFrequencyDescending_WhenFrequenciesDiffer()
    {
        var analyzer = CreateAnalyzer();

        var result = analyzer.Analyze(new[]
        {
            "альфа",
            "бета",
            "бета",
            "гамма",
            "гамма",
            "гамма"
        });

        var expected = new[]
        {
            new WordFrequency("гамма", 3),
            new WordFrequency("бета", 2),
            new WordFrequency("альфа", 1)
        };

        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void ShouldSortWordsAlphabetically_WhenFrequenciesAreEqual()
    {
        var analyzer = CreateAnalyzer();

        var result = analyzer.Analyze(new[]
        {
            "яблоко",
            "арбуз",
            "банан"
        });

        var expected = new[]
        {
            new WordFrequency("арбуз", 1),
            new WordFrequency("банан", 1),
            new WordFrequency("яблоко", 1)
        };

        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void ShouldReturnEmptyCollection_WhenInputIsEmpty()
    {
        var analyzer = CreateAnalyzer();

        var result = analyzer.Analyze(Array.Empty<string>());

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void ShouldReturnEmptyCollection_WhenAllWordsAreFilteredOut()
    {
        var analyzer = CreateAnalyzer(new[] { "и", "в" });

        var result = analyzer.Analyze(new[]
        {
            "и",
            "в",
            " И ",
            " В "
        });

        Assert.That(result, Is.Empty);
    }

    private static WordFrequencyAnalyzer CreateAnalyzer(IEnumerable<string>? stopWords = null)
    {
        var normalizer = new CompositeWordNormalizer(new IWordNormalizer[]
        {
            new TrimWordNormalizer(),
            new LowercaseWordNormalizer()
        });

        var filters = new List<IWordFilter>
        {
            new NonEmptyWordFilter()
        };

        if (stopWords is not null)
            filters.Add(new StopWordFilter(stopWords, normalizer));

        return new WordFrequencyAnalyzer(normalizer, filters);
    }
}
