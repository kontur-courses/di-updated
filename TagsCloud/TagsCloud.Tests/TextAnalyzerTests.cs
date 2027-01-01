using FluentAssertions;
using TagsCloud.Core;
using TagsCloud.Core.Converters;
using TagsCloud.Core.Models;
using TagsCloud.Core.WordExtractors;
using TagsCloud.Core.WordPreprocessing;
using TagsCloud.Core.WordPreprocessing.Filters;

namespace TagsCloud.Tests;

[TestFixture]
public class TextAnalyzerTests
{
    private string tempDir;

    [SetUp]
    public void SetUp()
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"tagscloud-analyzer-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(tempDir))
            Directory.Delete(tempDir, recursive: true);
    }

    [Test]
    public void Analyze_ShouldNormalizeCaseRemoveBoringAndBlankWordsAndCountFrequencies()
    {
        var filePath = Path.Combine(tempDir, "input.txt");
        File.WriteAllLines(filePath,
        [
            "  Код ",
            "и",
            "КОД",
            "   ",
            "Архитектура",
            "The",
            "архитектура",
            "код",
            "тест",
            "на"
        ]);

        var analyzer = CreateDefaultAnalyzer();

        var result = analyzer.Analyze(new TextAnalysisSettings(filePath));

        result.Should().Equal(
            new WordFrequency("код", 3),
            new WordFrequency("архитектура", 2),
            new WordFrequency("тест", 1));
    }

    [Test]
    public void Analyze_ShouldReturnEmpty_WhenAllWordsAreFilteredOut()
    {
        var filePath = Path.Combine(tempDir, "boring.txt");
        File.WriteAllLines(filePath, ["и", "в", "   ", "the", "AND"]);

        var analyzer = CreateDefaultAnalyzer();

        var result = analyzer.Analyze(new TextAnalysisSettings(filePath));

        result.Should().BeEmpty();
    }

    [Test]
    public void Analyze_ShouldThrowNotSupportedException_WhenExtractionModeIsUnknown()
    {
        var filePath = Path.Combine(tempDir, "input.txt");
        File.WriteAllText(filePath, "hello");
        var analyzer = CreateDefaultAnalyzer();

        var action = () => analyzer.Analyze(new TextAnalysisSettings(filePath, ExtractionMode: "unknown"));

        action.Should().Throw<NotSupportedException>();
    }

    [Test]
    public void Analyze_ShouldApplyNormalizersInOrderAndPassSettingsToFilters()
    {
        var filePath = Path.Combine(tempDir, "custom.txt");
        File.WriteAllLines(filePath, ["  Apple ", "Banana", "Avocado", "apple"]);

        var loader = new FileDocumentLoader([new TxtDocumentConverter()]);
        var analyzer = new TextAnalyzer(
            loader,
            [new LineWordExtractor()],
            [new TrimPrefixNormalizer("a", order: 10), new LowerCaseNormalizer()],
            [new NonEmptyWordFilter(), new MinLengthFilter(5)],
            new WordFrequencyCounter());

        var result = analyzer.Analyze(new TextAnalysisSettings(filePath));

        result.Should().Equal(
            new WordFrequency("banana", 1),
            new WordFrequency("vocado", 1));
    }

    [Test]
    public void Analyze_ShouldRespectBoringWordSettingsAndAllowedPartsOfSpeech()
    {
        var filePath = Path.Combine(tempDir, "settings.txt");
        File.WriteAllLines(filePath, ["и", "код", "облако", "бежать", "тест"]);

        var loader = new FileDocumentLoader([new TxtDocumentConverter()]);
        var analyzer = new TextAnalyzer(
            loader,
            [new LineWordExtractor()],
            [new LowerCaseNormalizer(), new TestPosAssignerNormalizer()],
            [
                new NonEmptyWordFilter(),
                new BoringWordsFilter([new DefaultBoringWordsProvider()]),
                new PartOfSpeechFilter()
            ],
            new WordFrequencyCounter());

        var settings = new TextAnalysisSettings(filePath)
        {
            UseDefaultBoringWords = true,
            AdditionalBoringWords = ["тест"],
            ExcludedBoringWords = ["и"],
            AllowedPartsOfSpeech = new HashSet<PartOfSpeech> { PartOfSpeech.Noun, PartOfSpeech.Conjunction }
        };

        var result = analyzer.Analyze(settings);

        result.Should().Equal(
            new WordFrequency("и", 1),
            new WordFrequency("код", 1),
            new WordFrequency("облако", 1));
    }

    private static TextAnalyzer CreateDefaultAnalyzer()
    {
        var loader = new FileDocumentLoader([new TxtDocumentConverter()]);
        return new TextAnalyzer(
            loader,
            [new LineWordExtractor()],
            [new LowerCaseNormalizer()],
            [
                new NonEmptyWordFilter(),
                new BoringWordsFilter([new DefaultBoringWordsProvider()]),
                new PartOfSpeechFilter()
            ],
            new WordFrequencyCounter());
    }

    private class TrimPrefixNormalizer(string prefix, int order = 0) : IWordNormalizer
    {
        public int Order => order;

        public WordToken Normalize(WordToken token) =>
            token.Value.StartsWith(prefix, StringComparison.Ordinal)
                ? token with { Value = token.Value[prefix.Length..] }
                : token;
    }

    private class TestPosAssignerNormalizer : IWordNormalizer
    {
        public int Order => 10;

        public WordToken Normalize(WordToken token) => token.Value switch
        {
            "и" => token with { PartOfSpeech = PartOfSpeech.Conjunction },
            "бежать" => token with { PartOfSpeech = PartOfSpeech.Verb },
            _ => token with { PartOfSpeech = PartOfSpeech.Noun }
        };
    }

    private class MinLengthFilter(int minLength) : IWordFilter
    {
        public IEnumerable<WordToken> Filter(IEnumerable<WordToken> tokens, TextAnalysisSettings settings) =>
            tokens.Where(token => token.Value.Length >= minLength);
    }
}
