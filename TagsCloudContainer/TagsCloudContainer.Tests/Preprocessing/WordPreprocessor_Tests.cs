using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Preprocessing.Filters;
using TagsCloudContainer.Core.Preprocessing.Transformers;

namespace TagsCloudContainer.Tests.Preprocessing;

[TestFixture]
public class WordPreprocessor_Tests
{
    [Test]
    public void LowerCaseWordTransformer_MixedCaseAndSpaces_ConvertsToTrimmedLowerCase()
    {
        var transformer = new LowerCaseWordTransformer();

        transformer.Transform("  ПрИвЕт  ").Should().Be("привет");
        transformer.Transform("TagsCloud").Should().Be("tagscloud");
    }

    [Test]
    public void BoringWordsFilter_DefaultProvider_ExcludesRussianBoringWords()
    {
        var filter = new BoringWordsFilter([new DefaultBoringWordsProvider()]);

        filter.ShouldInclude("и").Should().BeFalse();
        filter.ShouldInclude("на").Should().BeFalse();
        filter.ShouldInclude("он").Should().BeFalse();
        filter.ShouldInclude("чтобы").Should().BeFalse();

        filter.ShouldInclude("облако").Should().BeTrue();
        filter.ShouldInclude("алгоритм").Should().BeTrue();
    }

    [Test]
    public void BoringWordsFilter_MultipleProviders_MergesAllBoringWords()
    {
        var customProvider = new CustomBoringWordsProvider(["foobar", "тест"]);
        var filter = new BoringWordsFilter([new DefaultBoringWordsProvider(), customProvider]);

        filter.ShouldInclude("и").Should().BeFalse();
        filter.ShouldInclude("foobar").Should().BeFalse();
        filter.ShouldInclude("ТЕСТ").Should().BeFalse();
        filter.ShouldInclude("облако").Should().BeTrue();
    }

    [Test]
    public void Process_AppliesTransformersBeforeFiltersAndSkipsEmptyResults()
    {
        var preprocessor = new WordPreprocessor(
            [new LowerCaseWordTransformer()],
            [new BoringWordsFilter([new DefaultBoringWordsProvider()])]);

        var input = new[] { "  Облако ", "И", "ЧТОБЫ", "   ", "ОБЛАКО", "Код", "на" };

        var result = preprocessor.Process(input).ToArray();

        result.Should().Equal("облако", "облако", "код");
    }

    private class CustomBoringWordsProvider(IEnumerable<string> words) : IBoringWordsProvider
    {
        private readonly HashSet<string> words = new(words, StringComparer.OrdinalIgnoreCase);

        public IReadOnlySet<string> GetBoringWords() => words;
    }
}
