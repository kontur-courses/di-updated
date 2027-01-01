using FluentAssertions;
using TagsCloud.Core.Models;
using TagsCloud.Core.WordPreprocessing;
using TagsCloud.Core.WordPreprocessing.Filters;

namespace TagsCloud.Tests.WordPreprocessing;

[TestFixture]
public class WordFiltersTests
{
    private static readonly TextAnalysisSettings DefaultSettings = new("input.txt");

    [TestCase("", false)]
    [TestCase("   ", false)]
    [TestCase("\t\r\n", false)]
    [TestCase("word", true)]
    public void NonEmptyWordFilter_ShouldFilterBlankTokens(string value, bool expected)
    {
        var filter = new NonEmptyWordFilter();

        var actual = filter.Filter([new WordToken(value)], DefaultSettings).Any();

        actual.Should().Be(expected);
    }

    [Test]
    public void BoringWordsFilter_ShouldCombineMultipleProvidersIgnoringCaseAndWhitespace()
    {
        var provider1 = new StubBoringWordsProvider(["  the ", "and", "", null!]);
        var provider2 = new StubBoringWordsProvider(["И", "на"]);
        var filter = new BoringWordsFilter([provider1, provider2]);

        var tokens = new[]
        {
            new WordToken("THE"),
            new WordToken("и"),
            new WordToken("На"),
            new WordToken("архитектура")
        };

        var result = filter.Filter(tokens, DefaultSettings).Select(t => t.Value);

        result.Should().Equal("архитектура");
    }

    [Test]
    public void BoringWordsFilter_ShouldApplyAdditionalAndExcludedWordsFromSettings()
    {
        var provider = new StubBoringWordsProvider(["и", "на"]);
        var filter = new BoringWordsFilter([provider]);
        var settings = new TextAnalysisSettings("input.txt")
        {
            AdditionalBoringWords = ["  тест "],
            ExcludedBoringWords = ["НА"]
        };

        var tokens = new[]
        {
            new WordToken("и"),
            new WordToken("на"),
            new WordToken("Тест"),
            new WordToken("код")
        };

        var result = filter.Filter(tokens, settings).Select(t => t.Value);

        result.Should().Equal("на", "код");
    }

    [Test]
    public void DefaultBoringWordsProvider_ShouldContainCommonRussianAndEnglishStopWordsWhenEnabled()
    {
        var provider = new DefaultBoringWordsProvider();
        var words = provider.GetWords(DefaultSettings).ToList();

        words.Should().NotBeEmpty();
        words.Should().NotContain(w => string.IsNullOrWhiteSpace(w));
        words.Should().Contain(["и", "в", "на", "он", "что", "the", "and", "is", "of"]);
    }

    [Test]
    public void DefaultBoringWordsProvider_ShouldReturnEmptyWhenDisabledInSettings()
    {
        var provider = new DefaultBoringWordsProvider();
        var settings = new TextAnalysisSettings("input.txt") { UseDefaultBoringWords = false };

        var words = provider.GetWords(settings);

        words.Should().BeEmpty();
    }

    [Test]
    public void PartOfSpeechFilter_ShouldKeepAllTokens_WhenAllowedPartsOfSpeechIsNull()
    {
        var filter = new PartOfSpeechFilter();
        var tokens = new[]
        {
            new WordToken("дом", PartOfSpeech.Noun),
            new WordToken("бежать", PartOfSpeech.Verb)
        };

        var result = filter.Filter(tokens, DefaultSettings);

        result.Should().Equal(tokens);
    }

    [Test]
    public void PartOfSpeechFilter_ShouldFilterByAllowedPartsOfSpeech_WhenConfigured()
    {
        var filter = new PartOfSpeechFilter();
        var settings = new TextAnalysisSettings("input.txt")
        {
            AllowedPartsOfSpeech = new HashSet<PartOfSpeech> { PartOfSpeech.Noun, PartOfSpeech.Adjective }
        };
        var tokens = new[]
        {
            new WordToken("дом", PartOfSpeech.Noun),
            new WordToken("красивый", PartOfSpeech.Adjective),
            new WordToken("бежать", PartOfSpeech.Verb),
            new WordToken("нечто", PartOfSpeech.Unknown)
        };

        var result = filter.Filter(tokens, settings).Select(t => t.Value);

        result.Should().Equal("дом", "красивый");
    }

    private class StubBoringWordsProvider(IEnumerable<string> words) : IBoringWordsProvider
    {
        public IEnumerable<string> GetWords(TextAnalysisSettings settings) => words;
    }
}
